using System.Diagnostics;
using QuerySenseApp.Application.Agent;

namespace QuerySenseApp.Application.Evals
{
    /// <summary>
    /// Runs the eval cases against the live agent and checks each result.
    /// A failing or crashing case never stops the rest of the run.
    /// </summary>
    public class EvalRunner
    {
        private readonly IStageAgentService _agent;
        private readonly IEvalCaseSource _source;

        public EvalRunner(IStageAgentService agent, IEvalCaseSource source)
        {
            _agent = agent;
            _source = source;
        }

        public IReadOnlyList<EvalCase> Cases => _source.Load();

        public async Task<EvalRunResult> RunAsync(IEnumerable<string>? ids, CancellationToken cancellationToken)
        {
            var wanted = ids?.ToHashSet(StringComparer.OrdinalIgnoreCase);
            var cases = Cases.Where(c => wanted is null || wanted.Count == 0 || wanted.Contains(c.Id)).ToList();

            var run = new EvalRunResult { Total = cases.Count };
            var total = Stopwatch.StartNew();

            foreach (var testCase in cases)
            {
                run.Results.Add(await RunCaseAsync(testCase, cancellationToken));
            }

            run.Passed = run.Results.Count(r => r.Passed);
            run.DurationMs = total.ElapsedMilliseconds;
            return run;
        }

        private async Task<EvalCaseResult> RunCaseAsync(EvalCase testCase, CancellationToken cancellationToken)
        {
            var result = new EvalCaseResult { Id = testCase.Id, Prompt = testCase.Prompt, Mode = testCase.Mode };
            var timer = Stopwatch.StartNew();

            try
            {
                var agentMode = testCase.Mode.Equals("agent", StringComparison.OrdinalIgnoreCase);
                var response = agentMode
                    ? await _agent.RunAgentAsync(testCase.Prompt, cancellationToken)
                    : await _agent.AskAsync(testCase.Prompt, null, cancellationToken);

                var used = response.FunctionsUsed.Concat(response.Steps.Select(s => s.Function)).Distinct().ToList();
                result.FunctionsUsed = used;
                result.StepCount = response.Steps.Count;
                result.Answer = response.Response;

                result.Checks.Add(EvalChecks.Succeeded(response));
                result.Checks.Add(EvalChecks.HasAnswer(response));
                if (testCase.ExpectedFunctions.Count > 0)
                    result.Checks.Add(EvalChecks.ExpectedFunctionsCalled(testCase.ExpectedFunctions, used));
                if (agentMode && testCase.MaxSteps is int budget)
                    result.Checks.Add(EvalChecks.WithinStepBudget(budget, response.Steps.Count, response.StepLimitReached));
                if (testCase.CheckGrounding)
                    result.Checks.Add(EvalChecks.Grounded(response.Response, testCase.Prompt, response.Data.Select(d => d.Result)));
            }
            catch (Exception ex)
            {
                result.Checks.Add(new EvalCheck { Name = "Ran without error", Passed = false, Detail = ex.Message });
            }

            timer.Stop();
            result.DurationMs = timer.ElapsedMilliseconds;
            result.Passed = result.Checks.Count > 0 && result.Checks.All(c => c.Passed);
            return result;
        }
    }
}
