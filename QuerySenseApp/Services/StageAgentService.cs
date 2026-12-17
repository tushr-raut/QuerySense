using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using QuerySenseApp.Plugins;
using QuerySenseApp.Models;
using QuerySenseApp.Services;

namespace QuerySenseApp.Services
{
    /// <summary>
    /// LLM-Powered Agent Service using Microsoft Semantic Kernel with automatic plugin function calling.
    /// </summary>
    public class StageAgentService : IStageAgentService
    {
        private readonly Kernel _kernel;
        private readonly IChatCompletionService? _chatCompletion;
        private readonly IConversationMemoryStore _conversationStore;
        private readonly FunctionInvocationTracker _invocationTracker;
        private readonly LlmOptions _options;
        private readonly ILogger<StageAgentService> _logger;
        private readonly StagePlugin _stagePlugin;
        private readonly AgentLoopGuard _loopGuard;
        private readonly AgentOptions _agentOptions;

        public StageAgentService(Kernel kernel, IServiceProvider serviceProvider, IConversationMemoryStore conversationStore, FunctionInvocationTracker invocationTracker,
            IOptions<LlmOptions> options, AgentLoopGuard loopGuard, IOptions<AgentOptions> agentOptions, ILogger<StageAgentService> logger)
        {
            _kernel = kernel;
            _chatCompletion = serviceProvider.GetService<IChatCompletionService>();
            _conversationStore = conversationStore;
            _invocationTracker = invocationTracker;
            _options = options.Value;
            _loopGuard = loopGuard;
            _agentOptions = agentOptions.Value;
            _logger = logger;
            _stagePlugin = serviceProvider.GetRequiredService<StagePlugin>();
        }

        public async Task<AgentQueryResponse> AskAsync(string question, string? conversationId = null, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(question))
            {
                return BuildErrorResponse("Question cannot be empty.", question, conversationId);
            }

            if (!EnsureLlmReady(out var configError))
            {
                return BuildErrorResponse(configError!, question, conversationId);
            }

            var activeConversationId = string.IsNullOrWhiteSpace(conversationId) ? null : conversationId.Trim();

            var chatHistory = new ChatHistory(BuildSystemPrompt());

            if (activeConversationId != null)
            {
                AppendMessages(chatHistory, _conversationStore.GetHistory(activeConversationId));
            }

            chatHistory.AddUserMessage(question);

            return await ExecuteAgentTurnAsync(chatHistory, userMessage: question, conversationId: activeConversationId,
                persistToStore: activeConversationId != null, cancellationToken: cancellationToken);
        }

        public async Task<AgentQueryResponse> ChatAsync(AgentChatRequest request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BuildErrorResponse("Message cannot be empty.", request.Message, request.ConversationId);
            }

            if (!EnsureLlmReady(out var configError))
            {
                return BuildErrorResponse(configError!, request.Message, request.ConversationId);
            }

            var hasClientHistory = request.History is { Count: > 0 };
            var activeConversationId = string.IsNullOrWhiteSpace(request.ConversationId) ? (hasClientHistory ? null : Guid.NewGuid().ToString("N")) : request.ConversationId.Trim();

            var chatHistory = new ChatHistory(BuildSystemPrompt());

            if (hasClientHistory)
            {
                AppendMessages(chatHistory, request.History!);
            }
            else if (activeConversationId != null)
            {
                AppendMessages(chatHistory, _conversationStore.GetHistory(activeConversationId));
            }

            // Ground every chat turn in live data so follow-ups cannot reuse stale earlier answers.
            var liveContext = await BuildLiveOverdueContextAsync();
            chatHistory.AddUserMessage(liveContext + request.Message);

            return await ExecuteAgentTurnAsync(chatHistory, userMessage: request.Message,
                conversationId: activeConversationId, persistToStore: activeConversationId != null && !hasClientHistory,
                requireToolCall: true, cancellationToken: cancellationToken);
        }

        public async Task<AgentQueryResponse> GetSummaryAsync(CancellationToken cancellationToken = default)
        {
            const string summaryQuestion = "Provide a comprehensive executive summary of our current case situation. " +
                "Include overall statistics, overdue cases (highlighting the most urgent ones), " + "upcoming deadlines within the next 7 days, and prioritized actionable recommendations.";

            if (!EnsureLlmReady(out var configError))
            {
                return BuildErrorResponse(configError!, summaryQuestion, null);
            }

            var summarySystemPrompt =
                BuildSystemPrompt() + " You are acting as a case management analyst generating an executive status report. " +
                "Always call the available statistics, overdue, and upcoming deadline functions to gather exact data before summarizing.";

            var chatHistory = new ChatHistory(summarySystemPrompt);
            chatHistory.AddUserMessage(summaryQuestion);

            return await ExecuteAgentTurnAsync(chatHistory, userMessage: summaryQuestion, conversationId: null,
                persistToStore: false, cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Agent mode: the model plans, calls several functions in a loop (feeding each result into the
        /// next decision), and stops with an answer. The step trace is returned with the response.
        /// </summary>
        public async Task<AgentQueryResponse> RunAgentAsync(string goal, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(goal))
            {
                return BuildErrorResponse("Goal cannot be empty.", goal, null);
            }

            if (!EnsureLlmReady(out var configError))
            {
                return BuildErrorResponse(configError!, goal, null);
            }

            _loopGuard.Reset(_agentOptions.MaxSteps);

            var chatHistory = new ChatHistory(BuildAgentSystemPrompt());
            chatHistory.AddUserMessage(goal);

            // Auto (not Required): the model may call functions repeatedly until it can answer.
            var response = await ExecuteAgentTurnAsync(chatHistory, userMessage: goal, conversationId: null,
                persistToStore: false, requireToolCall: false, maxTokens: _agentOptions.MaxTokens, cancellationToken: cancellationToken);

            response.Steps = _loopGuard.Steps.ToList();
            response.StepLimitReached = _loopGuard.LimitReached;
            return response;
        }

        public AgentStatusResponse GetStatus()
        {
            var isConfigured = _options.IsConfigured(out var reason) && _chatCompletion != null;
            var statusMessage = isConfigured ? $"LLM agent is ready using provider '{_options.Provider}' and model '{_options.GetActiveModel()}'."
                : reason ?? "IChatCompletionService is not registered.";

            var functions = _kernel.Plugins
                .SelectMany(plugin => plugin.Select(fn => new KernelFunctionInfo
                {
                    PluginName = plugin.Name,
                    Name = fn.Name,
                    Description = fn.Description,
                    Parameters = fn.Metadata.Parameters.Select(p => new KernelParameterInfo
                    {
                        Name = p.Name,
                        Description = p.Description,
                        IsRequired = p.IsRequired,
                        ParameterType = p.ParameterType?.Name
                    }).ToList()
                }))
                .OrderBy(f => f.PluginName)
                .ThenBy(f => f.Name)
                .ToList();

            return new AgentStatusResponse
            {
                IsConfigured = isConfigured,
                Provider = _options.Provider,
                Model = _options.GetActiveModel(),
                StatusMessage = statusMessage,
                AvailableFunctions = functions,
                Timestamp = DateTime.UtcNow
            };
        }

        public bool ClearConversation(string conversationId)
        {
            if (string.IsNullOrWhiteSpace(conversationId))
            {
                return false;
            }

            return _conversationStore.Remove(conversationId.Trim());
        }

        private async Task<AgentQueryResponse> ExecuteAgentTurnAsync(ChatHistory chatHistory, string userMessage, string? conversationId,
            bool persistToStore, bool requireToolCall = false, int? maxTokens = null, CancellationToken cancellationToken = default)
        {
            _invocationTracker.Reset();

            var executionSettings = new OpenAIPromptExecutionSettings
            {
                // Chat turns must fetch live data in this request. Required forces the first call,
                // then SK stops advertising tools, so the model answers without looping.
                FunctionChoiceBehavior = requireToolCall
                    ? FunctionChoiceBehavior.Required()
                    : FunctionChoiceBehavior.Auto(),
                Temperature = _options.Temperature,
                TopP = _options.TopP,
                MaxTokens = maxTokens ?? _options.MaxTokens
            };

            _logger.LogInformation("Sending prompt to LLM ({Provider}/{Model}) with {PluginCount} registered plugin(s)", _options.Provider, _options.GetActiveModel(), _kernel.Plugins.Count);

            ChatMessageContent result = new ChatMessageContent();
            try
            {
                result = await _chatCompletion!.GetChatMessageContentAsync(
                        chatHistory,
                        executionSettings: executionSettings,
                        kernel: _kernel,
                        cancellationToken: cancellationToken);
            }
            catch (Exception)
            {

                throw;
            }

            var answer = result.Content ?? string.Empty;

            if (persistToStore && conversationId != null)
            {
                _conversationStore.AppendTurn(conversationId, userMessage, answer);
            }

            var invocations = _invocationTracker.Invocations.ToList();
            var functionsUsed = invocations
                .Select(i => i.FunctionName)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            _logger.LogInformation(
                "LLM agent turn completed. Functions invoked: {Functions}",
                functionsUsed.Count > 0 ? string.Join(", ", functionsUsed) : "none");

            return new AgentQueryResponse
            {
                Success = true,
                Message = "Query processed successfully",
                Response = answer,
                Question = userMessage,
                ConversationId = conversationId,
                FunctionsUsed = functionsUsed,
                Data = invocations,
                Provider = _options.Provider,
                Model = _options.GetActiveModel(),
                Timestamp = DateTime.UtcNow
            };
        }

        private bool EnsureLlmReady(out string? reason)
        {
            if (!_options.IsConfigured(out reason))
            {
                return false;
            }

            if (_chatCompletion == null)
            {
                reason = "Chat completion service is not registered. Verify your 'Llm' configuration and restart the application.";
                return false;
            }

            reason = null;
            return true;
        }

        private async Task<string> BuildLiveOverdueContextAsync()
        {
            try
            {
                var overdue = await _stagePlugin.GetOverdueStages(10);
                if (overdue.Count == 0)
                {
                    return "Live data: there are no overdue stages right now.\n\nUser question: ";
                }

                var lines = overdue.Select(s =>
                    $"Recno={s.Recno}; Title={s.Title}; Deadline={s.Deadlinedate:yyyy-MM-dd}; DaysOverdue={s.DaysOverdue}");

                return "Live overdue stages (fetched just now, authoritative, oldest deadline first):\n" +
                       string.Join("\n", lines) + "\n\nUser question: ";
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not prefetch live overdue stages for chat turn");
                return string.Empty;
            }
        }

        private string BuildAgentSystemPrompt() =>
            "You are an autonomous case management agent. Work toward the user's goal in steps: " +
            "first decide what data you need, then call functions (several if needed, and use one result to choose the next call, " +
            "for example fetch details for specific stages), then check that the results answer the goal, then give a concise final answer. " +
            "Use only data returned by functions in this run. If data is missing or a function fails, say what is missing instead of guessing. " +
            "Never call the same function with the same arguments twice. Stop calling functions once you can answer. " +
            $"Current UTC date: {DateTime.UtcNow:yyyy-MM-dd}.";

        private string BuildSystemPrompt()
        {
            if (!string.IsNullOrWhiteSpace(_options.SystemPrompt))
            {
                return $"{_options.SystemPrompt}\nCurrent UTC date: {DateTime.UtcNow:yyyy-MM-dd}.";
            }

            return
                "You are a concise case management AI assistant backed by Microsoft Semantic Kernel. " +
                "For every question about stages or cases, you MUST call a plugin function in the current turn to get live data, even if the conversation already contains an earlier answer. " +
                "Treat earlier assistant messages as context only, never as a source of data. " +
                "Use only IDs, titles, dates, and counts returned by a function call in this turn; if a function does not return the needed fact, say so. " +
                "Reply briefly in plain bullets (one line per stage: ID, title, deadline, days overdue). " +
                $"Current UTC date: {DateTime.UtcNow:yyyy-MM-dd}.";
        }

        private static void AppendMessages(ChatHistory chatHistory, IEnumerable<AgentChatMessage> messages)
        {
            foreach (var msg in messages)
            {
                if (string.IsNullOrWhiteSpace(msg.Content))
                {
                    continue;
                }

                if (msg.Role.Equals("user", StringComparison.OrdinalIgnoreCase))
                {
                    chatHistory.AddUserMessage(msg.Content);
                }
                else if (msg.Role.Equals("assistant", StringComparison.OrdinalIgnoreCase))
                {
                    chatHistory.AddAssistantMessage(msg.Content);
                }
            }
        }

        private AgentQueryResponse BuildErrorResponse(string message, string? question, string? conversationId)
        {
            return new AgentQueryResponse
            {
                Success = false,
                Message = message,
                Question = question,
                ConversationId = conversationId,
                Provider = _options.Provider,
                Model = _options.GetActiveModel(),
                Timestamp = DateTime.UtcNow
            };
        }
    }
}
