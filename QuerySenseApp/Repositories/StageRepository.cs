using Microsoft.EntityFrameworkCore;
using QuerySenseApp.Data;
using QuerySenseApp.Models;

namespace QuerySenseApp.Repositories
{
    public class StageRepository : IStageRepository
    {
        private readonly StageDbContext _dbContext;

        public StageRepository(StageDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<StageDto>> GetOverdueStagesAsync(int maxResults = 5, CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Stages
                .AsNoTracking()
                .Where(s => s.Calcdays.HasValue && s.Useddays.HasValue && s.Calcdays.Value < s.Useddays.Value && !s.Closedate.HasValue)
                .OrderBy(s => s.Deadlinedate == null)
                .ThenBy(s => s.Deadlinedate)
                .AsQueryable();

            if (maxResults > 0)
            {
                query = query.Take(Math.Min(maxResults, 50));
            }

            return await query
                .Select(s => new StageDto
                {
                    Recno = s.Recno,
                    Title = s.Title,
                    Deadlinedate = s.Deadlinedate,
                    Calcdays = s.Calcdays,
                    Useddays = s.Useddays,
                    Remainingdays = s.Remainingdays,
                    ProlongedCalcdays = s.ProlongedCalcdays,
                    DaysOverdue = s.Useddays - s.Calcdays
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<int> GetOverdueStagesCountAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.Stages
                .AsNoTracking()
                .CountAsync(
                    s => s.Calcdays.HasValue && s.Useddays.HasValue && s.Calcdays.Value < s.Useddays.Value && !s.Closedate.HasValue,
                    cancellationToken);
        }

        public async Task<List<StageDto>> GetStagesByInitStatusAsync(int isInitialized, int maxResults = 10, CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Stages
                .AsNoTracking()
                .Where(s => s.Isinitialized == isInitialized)
                .OrderBy(s => s.Deadlinedate == null)
                .ThenBy(s => s.Deadlinedate)
                .AsQueryable();

            if (maxResults > 0)
            {
                query = query.Take(Math.Min(maxResults, 50));
            }

            return await query
                .Select(s => new StageDto
                {
                    Recno = s.Recno,
                    Title = s.Title,
                    Deadlinedate = s.Deadlinedate,
                    Remainingdays = s.Remainingdays,
                    Calcdays = s.Calcdays,
                    Useddays = s.Useddays,
                    ProlongedCalcdays = s.ProlongedCalcdays,
                    DaysOverdue = s.Calcdays.HasValue && s.Useddays.HasValue && s.Useddays.Value > s.Calcdays.Value
                        ? s.Useddays.Value - s.Calcdays.Value
                        : 0
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<List<StageDto>> GetClosedStagesAsync(int maxResults = 10, CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Stages
                .AsNoTracking()
                .Where(s => s.Closedate.HasValue)
                .OrderByDescending(s => s.Closedate)
                .AsQueryable();

            if (maxResults > 0)
            {
                query = query.Take(Math.Min(maxResults, 50));
            }

            return await query
                .Select(s => new StageDto
                {
                    Recno = s.Recno,
                    Title = s.Title,
                    Deadlinedate = s.Deadlinedate,
                    Closedate = s.Closedate,
                    Remainingdays = s.Remainingdays,
                    Calcdays = s.Calcdays,
                    ProlongedCalcdays = s.ProlongedCalcdays
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<List<StageDto>> GetUpcomingDeadlinesAsync(int daysAhead = 7, int maxResults = 10, CancellationToken cancellationToken = default)
        {
            var days = Math.Max(0, daysAhead);

            var query = _dbContext.Stages
                .AsNoTracking()
                .Where(s => s.Remainingdays.HasValue && s.Remainingdays.Value >= 0 && s.Remainingdays.Value <= days && !s.Closedate.HasValue)
                .OrderBy(s => s.Deadlinedate == null)
                .ThenBy(s => s.Deadlinedate)
                .AsQueryable();

            if (maxResults > 0)
            {
                query = query.Take(Math.Min(maxResults, 50));
            }

            return await query
                .Select(s => new StageDto
                {
                    Recno = s.Recno,
                    Title = s.Title,
                    Deadlinedate = s.Deadlinedate,
                    Remainingdays = s.Remainingdays,
                    Calcdays = s.Calcdays,
                    ProlongedCalcdays = s.ProlongedCalcdays
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<StageDto?> GetStageByIdAsync(int stageId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Stages
                .AsNoTracking()
                .Where(s => s.Recno == stageId)
                .Select(s => new StageDto
                {
                    Recno = s.Recno,
                    Title = s.Title,
                    Deadlinedate = s.Deadlinedate,
                    Closedate = s.Closedate,
                    Remainingdays = s.Remainingdays,
                    Calcdays = s.Calcdays,
                    Useddays = s.Useddays,
                    ProlongedCalcdays = s.ProlongedCalcdays,
                    Notes = s.Notes,
                    DaysOverdue = s.Calcdays.HasValue && s.Useddays.HasValue && s.Useddays.Value > s.Calcdays.Value && !s.Closedate.HasValue
                        ? s.Useddays.Value - s.Calcdays.Value
                        : 0
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<List<StageDto>> SearchStagesByKeywordAsync(string keyword, int maxResults = 10, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return new List<StageDto>();
            }

            var term = keyword.Trim();
            var query = _dbContext.Stages
                .AsNoTracking()
                .Where(s => (s.Title != null && s.Title.Contains(term))
                    || (s.Notes != null && s.Notes.Contains(term)))
                .OrderBy(s => s.Deadlinedate == null)
                .ThenBy(s => s.Deadlinedate)
                .AsQueryable();

            if (maxResults > 0)
            {
                query = query.Take(Math.Min(maxResults, 50));
            }

            return await query
                .Select(s => new StageDto
                {
                    Recno = s.Recno,
                    Title = s.Title,
                    Deadlinedate = s.Deadlinedate,
                    Closedate = s.Closedate,
                    Remainingdays = s.Remainingdays,
                    Calcdays = s.Calcdays,
                    Useddays = s.Useddays,
                    ProlongedCalcdays = s.ProlongedCalcdays,
                    Notes = s.Notes
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<StageStatisticsDto> GetStageStatisticsAsync(CancellationToken cancellationToken = default)
        {
            var total = await _dbContext.Stages.AsNoTracking().CountAsync(cancellationToken);
            var closed = await _dbContext.Stages.AsNoTracking().CountAsync(s => s.Closedate.HasValue, cancellationToken);
            var open = total - closed;
            var overdue = await GetOverdueStagesCountAsync(cancellationToken);
            var upcomingNext7Days = await _dbContext.Stages.AsNoTracking().CountAsync(
                s => s.Remainingdays.HasValue && s.Remainingdays.Value >= 0 && s.Remainingdays.Value <= 7 && !s.Closedate.HasValue,
                cancellationToken);
            var initialized = await _dbContext.Stages.AsNoTracking().CountAsync(s => s.Isinitialized == 1, cancellationToken);
            var uninitialized = await _dbContext.Stages.AsNoTracking().CountAsync(s => s.Isinitialized == 0, cancellationToken);

            return new StageStatisticsDto
            {
                TotalStages = total,
                OpenStages = open,
                OverdueStages = overdue,
                ClosedStages = closed,
                UpcomingDeadlinesNext7Days = upcomingNext7Days,
                InitializedStages = initialized,
                UninitializedStages = uninitialized,
                AsOfUtc = DateTime.UtcNow
            };
        }

        public async Task<List<StageDto>> GetAllStagesAsync(int maxResults = 10, CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Stages
                .AsNoTracking()
                .OrderBy(s => s.Deadlinedate == null)
                .ThenBy(s => s.Deadlinedate)
                .AsQueryable();

            if (maxResults > 0)
            {
                query = query.Take(Math.Min(maxResults, 50));
            }

            return await query
                .Select(s => new StageDto
                {
                    Recno = s.Recno,
                    Title = s.Title,
                    Deadlinedate = s.Deadlinedate,
                    Closedate = s.Closedate,
                    Remainingdays = s.Remainingdays,
                    Calcdays = s.Calcdays,
                    Useddays = s.Useddays,
                    ProlongedCalcdays = s.ProlongedCalcdays,
                    Notes = s.Notes,
                    Insertdate = s.Insertdate,
                    Updatedate = s.Updatedate,
                    Owner = s.Owner,
                    Orgunit = s.Orgunit,
                    DaysOverdue = s.Calcdays.HasValue && s.Useddays.HasValue && s.Useddays.Value > s.Calcdays.Value && !s.Closedate.HasValue
                        ? s.Useddays.Value - s.Calcdays.Value
                        : 0
                })
                .ToListAsync(cancellationToken);
        }
    }
}
