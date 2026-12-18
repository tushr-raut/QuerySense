using System.Collections;
using System.Diagnostics;
using System.Text.Json;
using Microsoft.SemanticKernel;
using QuerySenseApp.Application.Agent;

namespace QuerySenseApp.Infrastructure.AI
{
    /// <summary>
    /// Semantic Kernel auto-invocation filter for the agent loop: records a readable step trace
    /// and caps how many tool calls one run may make.
    /// </summary>
    public class AgentLoopGuard : IAutoFunctionInvocationFilter
    {
        private const int MaxBlockedCalls = 2;
        private readonly List<AgentStep> _steps = new();
        private int _maxSteps = int.MaxValue;
        private int _blocked;

        public IReadOnlyList<AgentStep> Steps => _steps;
        public bool LimitReached { get; private set; }

        public void Reset(int maxSteps)
        {
            _steps.Clear();
            _maxSteps = maxSteps;
            _blocked = 0;
            LimitReached = false;
        }

        public async Task OnAutoFunctionInvocationAsync(AutoFunctionInvocationContext context, Func<AutoFunctionInvocationContext, Task> next)
        {
            if (_steps.Count >= _maxSteps)
            {
                // Do not run the function. Tell the model to wrap up; stop the loop if it keeps asking.
                LimitReached = true;
                context.Result = new FunctionResult(context.Function,
                    "Step limit reached. Do not call more functions. Answer with the data you already have and say what is missing.");
                if (++_blocked > MaxBlockedCalls)
                {
                    context.Terminate = true;
                }
                return;
            }
            var timer = Stopwatch.StartNew();
            try
            {
                
                await next(context);
            }
            catch (Exception)
            {

                throw;
            }
            timer.Stop();


            _steps.Add(new AgentStep
            {
                Number = _steps.Count + 1,
                Plugin = context.Function.PluginName ?? string.Empty,
                Function = context.Function.Name,
                Arguments = context.Arguments.ToDictionary(k => k.Key, k => k.Value),
                ResultSummary = Summarize(context.Result.GetValue<object>()),
                DurationMs = timer.ElapsedMilliseconds
            });
        }

        private static string Summarize(object? value) => value switch
        {
            null => "no result",
            ICollection c => $"{c.Count} item(s)",
            string s => Truncate(s),
            _ => Truncate(JsonSerializer.Serialize(value))
        };

        private static string Truncate(string s) => s.Length <= 120 ? s : s[..120] + "...";
    }
}
