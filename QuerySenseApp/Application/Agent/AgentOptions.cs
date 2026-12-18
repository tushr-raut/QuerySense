namespace QuerySenseApp.Application.Agent
{
    public class AgentOptions
    {
        public const string SectionName = "Agent";

        /// <summary>Maximum tool calls the agent may make in one run.</summary>
        public int MaxSteps { get; set; } = 8;

        /// <summary>Token budget for agent runs (the chat default is too small for multi-step work).</summary>
        public int MaxTokens { get; set; } = 900;

        public BriefingOptions Briefing { get; set; } = new();
    }

    public class BriefingOptions
    {
        public bool Enabled { get; set; } = true;

        /// <summary>Daily run time in UTC, "HH:mm".</summary>
        public string RunAtUtc { get; set; } = "05:00";
    }
}
