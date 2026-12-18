using QuerySenseApp.Application.Briefing;

namespace QuerySenseApp.Infrastructure.Briefing
{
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
}
