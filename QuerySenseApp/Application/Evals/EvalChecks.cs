using System.Text.Json;
using System.Text.RegularExpressions;
using QuerySenseApp.Application.Agent;

namespace QuerySenseApp.Application.Evals
{
    /// <summary>Pure checks on an agent response, so they can be unit tested without an LLM.</summary>
    public static partial class EvalChecks
    {
        [GeneratedRegex(@"\b\d{5,}\b")]
        private static partial Regex RecordNumber();

        public static EvalCheck Succeeded(AgentQueryResponse r) => new()
        {
            Name = "Request succeeded", Passed = r.Success, Detail = r.Success ? "" : r.Message
        };

        public static EvalCheck HasAnswer(AgentQueryResponse r) => new()
        {
            Name = "Answer is not empty", Passed = !string.IsNullOrWhiteSpace(r.Response), Detail = ""
        };

        public static EvalCheck ExpectedFunctionsCalled(IEnumerable<string> expected, IEnumerable<string> used)
        {
            var missing = expected.Except(used, StringComparer.OrdinalIgnoreCase).ToList();
            return new EvalCheck
            {
                Name = "Expected functions called",
                Passed = missing.Count == 0,
                Detail = missing.Count == 0 ? "" : "Not called: " + string.Join(", ", missing)
            };
        }

        public static EvalCheck WithinStepBudget(int maxSteps, int steps, bool limitReached) => new()
        {
            Name = "Within step budget",
            Passed = steps <= maxSteps && !limitReached,
            Detail = steps <= maxSteps && !limitReached ? "" : $"{steps} steps, limit reached: {limitReached}, budget {maxSteps}"
        };

        /// <summary>
        /// Record numbers (5+ digits) in the answer must appear in a tool result or in the prompt.
        /// Catches invented stage ids.
        /// </summary>
        public static EvalCheck Grounded(string? answer, string prompt, IEnumerable<object?> toolResults)
        {
            var evidence = prompt + " " + string.Join(" ", toolResults.Select(r => JsonSerializer.Serialize(r)));
            var invented = RecordNumber().Matches(answer ?? "")
                .Select(m => m.Value).Distinct()
                .Where(n => !evidence.Contains(n)).ToList();
            return new EvalCheck
            {
                Name = "Answer is grounded in tool results",
                Passed = invented.Count == 0,
                Detail = invented.Count == 0 ? "" : "Not in any tool result: " + string.Join(", ", invented)
            };
        }
    }
}
