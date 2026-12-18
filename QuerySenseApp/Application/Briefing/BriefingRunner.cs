using QuerySenseApp.Application.Agent;

namespace QuerySenseApp.Application.Briefing
{
    /// <summary>Runs the agent once in its own DI scope (it is used by the schedule and the API).</summary>
    public class BriefingRunner : IBriefingRunner
    {
        private const string Goal =
            "Prepare the morning briefing for the case team. " +
            "1) Get the overall stage statistics. " +
            "2) Find the most overdue stages and the stages with deadlines in the next 7 days. " +
            "3) Fetch the details of the three most overdue stages. " +
            "4) Finish with three prioritized recommendations. Keep it under 200 words.";

        private readonly IServiceScopeFactory _scopes;
        private readonly IBriefingStore _store;
        private readonly IBriefingNotifier _notifier;

        public BriefingRunner(IServiceScopeFactory scopes, IBriefingStore store, IBriefingNotifier notifier)
        {
            _scopes = scopes;
            _store = store;
            _notifier = notifier;
        }

        public async Task<BriefingRecord> RunAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopes.CreateScope();
            var agent = scope.ServiceProvider.GetRequiredService<IStageAgentService>();

            var result = await agent.RunAgentAsync(Goal, cancellationToken);
            var record = new BriefingRecord(DateTime.UtcNow, result);
            _store.Save(record);

            if (result.Success)
            {
                await _notifier.NotifyAsync(record, cancellationToken);
            }
            return record;
        }
    }
}
