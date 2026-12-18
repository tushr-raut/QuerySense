using QuerySenseApp.Application.Agent;

namespace QuerySenseApp.Application.Briefing
{
    public record BriefingRecord(DateTime GeneratedUtc, AgentQueryResponse Result);

    public interface IBriefingStore
    {
        BriefingRecord? Latest { get; }
        IReadOnlyList<BriefingRecord> History { get; }
        void Save(BriefingRecord record);
    }

    /// <summary>Delivery channel for finished briefings. Replace the logger with email, Teams or Slack.</summary>
    public interface IBriefingNotifier
    {
        Task NotifyAsync(BriefingRecord briefing, CancellationToken cancellationToken);
    }

    public interface IBriefingRunner
    {
        Task<BriefingRecord> RunAsync(CancellationToken cancellationToken);
    }
}
