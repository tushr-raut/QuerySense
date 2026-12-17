using Microsoft.Extensions.Options;
using QuerySenseApp.Models;

namespace QuerySenseApp.Services
{
    public record BriefingRecord(DateTime GeneratedUtc, AgentQueryResponse Result);

    public interface IBriefingStore
    {
        BriefingRecord? Latest { get; }
        IReadOnlyList<BriefingRecord> History { get; }
        void Save(BriefingRecord record);
    }

    public class InMemoryBriefingStore : IBriefingStore
    {
        private readonly List<BriefingRecord> _items = new();
        private readonly object _lock = new();

        public BriefingRecord? Latest { get { lock (_lock) return _items.LastOrDefault(); } }
        public IReadOnlyList<BriefingRecord> History { get { lock (_lock) return _items.ToList(); } }

        public void Save(BriefingRecord record)
        {
            lock (_lock)
            {
                _items.Add(record);
                if (_items.Count > 14) _items.RemoveAt(0);
            }
        }
    }

    /// <summary>Delivery channel for finished briefings. Replace the logger with email, Teams or Slack.</summary>
    public interface IBriefingNotifier
    {
        Task NotifyAsync(BriefingRecord briefing, CancellationToken cancellationToken);
    }

    public class LogBriefingNotifier : IBriefingNotifier
    {
        private readonly ILogger<LogBriefingNotifier> _logger;
        public LogBriefingNotifier(ILogger<LogBriefingNotifier> logger) => _logger = logger;

        public Task NotifyAsync(BriefingRecord briefing, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Morning briefing ready ({Steps} steps):\n{Text}", briefing.Result.Steps.Count, briefing.Result.Response);
            return Task.CompletedTask;
        }
    }

    public interface IBriefingRunner
    {
        Task<BriefingRecord> RunAsync(CancellationToken cancellationToken);
    }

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

    /// <summary>Wakes up once a day at Agent:Briefing:RunAtUtc and produces the briefing.</summary>
    public class DailyBriefingService : BackgroundService
    {
        private readonly IBriefingRunner _runner;
        private readonly AgentOptions _options;
        private readonly ILogger<DailyBriefingService> _logger;

        public DailyBriefingService(IBriefingRunner runner, IOptions<AgentOptions> options, ILogger<DailyBriefingService> logger)
        {
            _runner = runner;
            _options = options.Value;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!_options.Briefing.Enabled) return;

            if (!TimeSpan.TryParse(_options.Briefing.RunAtUtc, out var runAt))
            {
                _logger.LogWarning("Agent:Briefing:RunAtUtc '{Value}' is not a valid time. Daily briefing disabled.", _options.Briefing.RunAtUtc);
                return;
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.UtcNow;
                var next = now.Date + runAt;
                if (next <= now) next = next.AddDays(1);

                try
                {
                    await Task.Delay(next - now, stoppingToken);
                    await _runner.RunAsync(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    // Never let one failed run kill the schedule.
                    _logger.LogError(ex, "Daily briefing run failed; will retry tomorrow.");
                }
            }
        }
    }
}
