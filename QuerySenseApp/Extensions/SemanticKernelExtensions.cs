using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using QuerySenseApp.Plugins;
using QuerySenseApp.Services;
using QuerySenseApp.Models;
using QuerySenseApp.Repositories;
using QuerySenseApp.Services;

namespace QuerySenseApp.Extensions
{
    public static class SemanticKernelExtensions
    {
        /// <summary>
        /// Registers the Semantic Kernel LLM-Powered Agent Architecture:
        /// - LLM Chat Completion service (OpenAI, Azure OpenAI, or Ollama/OpenAI-compatible)
        /// - Scoped Kernel with CasePlugin and FunctionInvocationTracker filter
        /// - Multi-turn conversation memory store and CaseAgentService orchestrator
        /// </summary>
        public static IServiceCollection AddSemanticKernelAgent(this IServiceCollection services, IConfiguration configuration)
        {
            var llmOptions = BindLlmOptions(configuration);

            services.Configure<LlmOptions>(opts =>
            {
                opts.Provider = llmOptions.Provider;
                opts.Temperature = llmOptions.Temperature;
                opts.TopP = llmOptions.TopP;
                opts.MaxTokens = llmOptions.MaxTokens;
                opts.SystemPrompt = llmOptions.SystemPrompt;
                opts.OpenAI = llmOptions.OpenAI;
                opts.AzureOpenAI = llmOptions.AzureOpenAI;
                opts.Ollama = llmOptions.Ollama;
            });

            RegisterChatCompletionService(services, llmOptions);

            services.Configure<AgentOptions>(configuration.GetSection(AgentOptions.SectionName));

            // Conversation memory persists across requests for multi-turn agent interactions
            services.AddSingleton<IConversationMemoryStore, InMemoryConversationStore>();

            // Scoped plugin & invocation tracker (aligned with EF Core CaseDbContext lifetime)
            services.AddScoped<IStageRepository, StageRepository>();
            services.AddScoped<StagePlugin>();
            services.AddScoped<FunctionInvocationTracker>();
            services.AddScoped<AgentLoopGuard>();

            // Daily briefing: store, delivery channel, runner and the scheduled background service
            services.AddSingleton<IBriefingStore, InMemoryBriefingStore>();
            services.AddSingleton<IBriefingNotifier, LogBriefingNotifier>();
            services.AddSingleton<IBriefingRunner, BriefingRunner>();
            services.AddHostedService<DailyBriefingService>();

            // Scoped Kernel per request: prevents cross-request DbContext sharing and duplicate plugin registration
            services.AddScoped(sp =>
            {
                var kernel = new Kernel(sp);

                var casePlugin = sp.GetRequiredService<StagePlugin>();
                kernel.Plugins.AddFromObject(casePlugin, nameof(StagePlugin));

                var tracker = sp.GetRequiredService<FunctionInvocationTracker>();
                kernel.FunctionInvocationFilters.Add(tracker);
                kernel.AutoFunctionInvocationFilters.Add(sp.GetRequiredService<AgentLoopGuard>());

                return kernel;
            });

            services.AddScoped<IStageAgentService, StageAgentService>();

            return services;
        }

        private static LlmOptions BindLlmOptions(IConfiguration configuration)
        {
            var options = new LlmOptions();
            configuration.GetSection(LlmOptions.SectionName).Bind(options);

            // Support top-level OpenAI / AzureOpenAI config blocks or standard env vars as convenient fallbacks
            if (string.IsNullOrWhiteSpace(options.OpenAI.ApiKey))
            {
                options.OpenAI.ApiKey =
                    configuration["OpenAI:ApiKey"] ??
                    Environment.GetEnvironmentVariable("OPENAI_API_KEY");
            }

            if (string.IsNullOrWhiteSpace(options.OpenAI.OrganizationId))
            {
                options.OpenAI.OrganizationId = configuration["OpenAI:OrganizationId"];
            }

            if (string.IsNullOrWhiteSpace(options.AzureOpenAI.Endpoint))
            {
                options.AzureOpenAI.Endpoint =
                    configuration["AzureOpenAI:Endpoint"] ??
                    Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT");
            }

            if (string.IsNullOrWhiteSpace(options.AzureOpenAI.ApiKey))
            {
                options.AzureOpenAI.ApiKey =
                    configuration["AzureOpenAI:ApiKey"] ??
                    Environment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY");
            }

            if (!string.IsNullOrWhiteSpace(configuration["AzureOpenAI:DeploymentName"]) &&
                string.IsNullOrWhiteSpace(configuration["Llm:AzureOpenAI:DeploymentName"]))
            {
                options.AzureOpenAI.DeploymentName = configuration["AzureOpenAI:DeploymentName"]!;
            }

            return options;
        }

        private static void RegisterChatCompletionService(IServiceCollection services, LlmOptions options)
        {
            if (!options.IsConfigured(out _))
            {
                // Allow the API to start cleanly so structured endpoints and /api/aiagent/status still work
                // even before LLM credentials are configured.
                return;
            }

            var provider = options.Provider.Trim().ToLowerInvariant();
            switch (provider)
            {
                case "openai":
                    services.AddOpenAIChatCompletion(
                        modelId: options.OpenAI.ModelId,
                        apiKey: options.OpenAI.ApiKey!,
                        orgId: string.IsNullOrWhiteSpace(options.OpenAI.OrganizationId)
                            ? null
                            : options.OpenAI.OrganizationId);
                    break;

                case "azureopenai":
                    services.AddAzureOpenAIChatCompletion(
                        deploymentName: options.AzureOpenAI.DeploymentName,
                        endpoint: options.AzureOpenAI.Endpoint!,
                        apiKey: options.AzureOpenAI.ApiKey!,
                        apiVersion: string.IsNullOrWhiteSpace(options.AzureOpenAI.ApiVersion)
                            ? null
                            : options.AzureOpenAI.ApiVersion);
                    break;

                case "ollama":
                    // Local models can be slow (especially on partial CPU offload) and tool-calling turns
                    // may send large function results, so allow a much longer timeout than the 100s default.
                    services.AddSingleton<IChatCompletionService>(sp =>
                    {
#pragma warning disable SKEXP0010
                        var httpClient = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
                        return new OpenAIChatCompletionService(
                            modelId: options.Ollama.ModelId,
                            endpoint: new Uri(options.Ollama.Endpoint),
                            apiKey: string.IsNullOrWhiteSpace(options.Ollama.ApiKey)
                                ? "ollama"
                                : options.Ollama.ApiKey,
                            httpClient: httpClient,
                            loggerFactory: sp.GetService<ILoggerFactory>());
#pragma warning restore SKEXP0010
                    });
                    break;
            }
        }
    }
}
