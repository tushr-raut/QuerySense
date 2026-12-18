using Microsoft.Extensions.Options;
using QuerySenseApp.Application.Agent;
using QuerySenseApp.Application.Briefing;

namespace QuerySenseApp.Infrastructure.Briefing
{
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
