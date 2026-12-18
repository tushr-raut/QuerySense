using Microsoft.SemanticKernel;
using QuerySenseApp.Application.Agent;

namespace QuerySenseApp.Infrastructure.AI
{
    /// <summary>
    /// Semantic Kernel filter that observes and records every plugin function call
    /// invoked automatically by the LLM during a single HTTP request.
    /// </summary>
    public class FunctionInvocationTracker : IFunctionInvocationFilter
    {
        private readonly ILogger<FunctionInvocationTracker> _logger;
        private readonly List<FunctionCallRecord> _invocations = new();

        public FunctionInvocationTracker(ILogger<FunctionInvocationTracker> logger)
        {
            _logger = logger;
        }

        public IReadOnlyList<FunctionCallRecord> Invocations => _invocations;

        public void Reset() => _invocations.Clear();

        public async Task OnFunctionInvocationAsync(
            FunctionInvocationContext context,
            Func<FunctionInvocationContext, Task> next)
        {
            var pluginName = context.Function.PluginName ?? string.Empty;
            var functionName = context.Function.Name;

            var args = context.Arguments
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

            _logger.LogInformation(
                "LLM invoking kernel function {PluginName}.{FunctionName} with {ArgCount} argument(s)",
                pluginName,
                functionName,
                args.Count);


            try
            {
                await next(context);
            }
            catch (Exception)
            {

                throw;
            }

            var resultValue = context.Result.GetValue<object>();

            _invocations.Add(new FunctionCallRecord
            {
                PluginName = pluginName,
                FunctionName = functionName,
                Arguments = args,
                Result = resultValue
            });

            _logger.LogInformation(
                "Completed kernel function {PluginName}.{FunctionName}",
                pluginName,
                functionName);
        }
    }
}
