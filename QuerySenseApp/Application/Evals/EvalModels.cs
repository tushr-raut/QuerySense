namespace QuerySenseApp.Application.Evals
{
    /// <summary>One test question for the agent, with what a good run must look like.</summary>
    public class EvalCase
    {
        public string Id { get; set; } = string.Empty;
        public string Prompt { get; set; } = string.Empty;

        /// <summary>"ask" runs a one-shot question. "agent" runs the multi-step agent.</summary>
        public string Mode { get; set; } = "ask";

        /// <summary>Functions that must be among those the agent called.</summary>
        public List<string> ExpectedFunctions { get; set; } = new();

        /// <summary>Agent mode only: the most tool calls a good run needs.</summary>
        public int? MaxSteps { get; set; }

        /// <summary>When true, record numbers in the answer must come from tool results.</summary>
        public bool CheckGrounding { get; set; } = true;
    }

    public class EvalCheck
    {
        public string Name { get; set; } = string.Empty;
        public bool Passed { get; set; }
        public string Detail { get; set; } = string.Empty;
    }

    public class EvalCaseResult
    {
        public string Id { get; set; } = string.Empty;
        public string Prompt { get; set; } = string.Empty;
        public string Mode { get; set; } = string.Empty;
        public bool Passed { get; set; }
        public List<string> FunctionsUsed { get; set; } = new();
        public int StepCount { get; set; }
        public long DurationMs { get; set; }
        public string? Answer { get; set; }
        public List<EvalCheck> Checks { get; set; } = new();
    }

    public class EvalRunResult
    {
        public DateTime RunAtUtc { get; set; } = DateTime.UtcNow;
        public int Total { get; set; }
        public int Passed { get; set; }
        public int Failed => Total - Passed;
        public bool AllPassed => Total > 0 && Passed == Total;
        public long DurationMs { get; set; }
        public List<EvalCaseResult> Results { get; set; } = new();
    }

    public class EvalRunRequest
    {
        /// <summary>Run only these case ids. Empty or missing runs every case.</summary>
        public List<string>? Ids { get; set; }
    }

    public interface IEvalCaseSource
    {
        IReadOnlyList<EvalCase> Load();
    }
}
