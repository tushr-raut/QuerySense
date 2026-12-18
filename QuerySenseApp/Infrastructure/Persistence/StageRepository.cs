using Microsoft.EntityFrameworkCore;
using QuerySenseApp.Application.Stages;
using QuerySenseApp.Domain;

namespace QuerySenseApp.Infrastructure.Persistence
{
    /// <summary>
    /// EF Core implementation of the stage queries. It owns no business rules:
    /// every filter comes from <see cref="StageRules"/> and every mapping from <see cref="StageMapper"/>.
    /// </summary>
    public class StageRepository : IStageRepository
    {
        private readonly StageDbContext _dbContext;

        public StageRepository(StageDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        private IQueryable<Stage> AllStages => _dbContext.Stages.AsNoTracking();

        private static IQueryable<Stage> ByDeadline(IQueryable<Stage> query) =>
            query.OrderBy(s => s.Deadlinedate == null).ThenBy(s => s.Deadlinedate);

        private static IQueryable<Stage> Page(IQueryable<Stage> query, int maxResults) =>
            StageRules.ClampPageSize(maxResults) is int size ? query.Take(size) : query;

        private static async Task<List<StageDto>> ToDtosAsync(IQueryable<Stage> query, StageView view, CancellationToken ct)
        {
            var stages = await query.ToListAsync(ct);
            return stages.Select(s => StageMapper.ToDto(s, view)).ToList();
        }

        public Task<List<StageDto>> GetOverdueStagesAsync(int maxResults = 5, CancellationToken cancellationToken = default) =>
            ToDtosAsync(Page(ByDeadline(AllStages.Where(StageRules.Overdue)), maxResults), StageView.Overdue, cancellationToken);

        public Task<int> GetOverdueStagesCountAsync(CancellationToken cancellationToken = default) =>
            AllStages.CountAsync(StageRules.Overdue, cancellationToken);

        public Task<List<StageDto>> GetStagesByInitStatusAsync(int isInitialized, int maxResults = 10, CancellationToken cancellationToken = default) =>
            ToDtosAsync(Page(ByDeadline(AllStages.Where(StageRules.HasInitStatus(isInitialized))), maxResults), StageView.Overdue, cancellationToken);

        public Task<List<StageDto>> GetClosedStagesAsync(int maxResults = 10, CancellationToken cancellationToken = default) =>
            ToDtosAsync(Page(AllStages.Where(StageRules.Closed).OrderByDescending(s => s.Closedate), maxResults), StageView.Closed, cancellationToken);

        public Task<List<StageDto>> GetUpcomingDeadlinesAsync(int daysAhead = 7, int maxResults = 10, CancellationToken cancellationToken = default) =>
            ToDtosAsync(Page(ByDeadline(AllStages.Where(StageRules.DueWithin(daysAhead))), maxResults), StageView.Upcoming, cancellationToken);

        public async Task<StageDto?> GetStageByIdAsync(int stageId, CancellationToken cancellationToken = default)
        {
            var stage = await AllStages.FirstOrDefaultAsync(s => s.Recno == stageId, cancellationToken);
            return stage is null ? null : StageMapper.ToDto(stage, StageView.Detail);
        }

        public Task<List<StageDto>> SearchStagesByKeywordAsync(string keyword, int maxResults = 10, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return Task.FromResult(new List<StageDto>());
            }

            var term = keyword.Trim();
            return ToDtosAsync(Page(ByDeadline(AllStages.Where(StageRules.MatchesKeyword(term))), maxResults), StageView.Search, cancellationToken);
        }

        public async Task<StageStatisticsDto> GetStageStatisticsAsync(CancellationToken cancellationToken = default)
        {
            var total = await AllStages.CountAsync(cancellationToken);
            var closed = await AllStages.CountAsync(StageRules.Closed, cancellationToken);

            return new StageStatisticsDto
            {
                TotalStages = total,
                OpenStages = total - closed,
                OverdueStages = await AllStages.CountAsync(StageRules.Overdue, cancellationToken),
                ClosedStages = closed,
                UpcomingDeadlinesNext7Days = await AllStages.CountAsync(StageRules.DueWithin(StageRules.UpcomingWindowDays), cancellationToken),
                InitializedStages = await AllStages.CountAsync(StageRules.HasInitStatus(1), cancellationToken),
                UninitializedStages = await AllStages.CountAsync(StageRules.HasInitStatus(0), cancellationToken),
                AsOfUtc = DateTime.UtcNow
            };
        }

        public Task<List<StageDto>> GetAllStagesAsync(int maxResults = 10, CancellationToken cancellationToken = default) =>
            ToDtosAsync(Page(ByDeadline(AllStages), maxResults), StageView.Full, cancellationToken);
    }
}
