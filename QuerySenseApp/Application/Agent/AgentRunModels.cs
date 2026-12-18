namespace QuerySenseApp.Application.Agent
{
    public class AgentRunRequest
    {
        public string Goal { get; set; } = string.Empty;
    }

    /// <summary>One tool call made by the agent, in order.</summary>
    public class AgentStep
    {
        public int Number { get; set; }
        public string Plugin { get; set; } = string.Empty;
        public string Function { get; set; } = string.Empty;
        public Dictionary<string, object?> Arguments { get; set; } = new();
        public string ResultSummary { get; set; } = string.Empty;
        public long DurationMs { get; set; }
    }
}
