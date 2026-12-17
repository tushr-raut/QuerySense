using QuerySenseApp.Models;

namespace QuerySenseApp.Repositories
{
    /// <summary>
    /// Single source of truth for stage data access and business rules (including overdue calculation),
    /// shared by Semantic Kernel plugins and REST controllers.
    /// </summary>
    public interface IStageRepository
    {
        Task<List<StageDto>> GetOverdueStagesAsync(int maxResults = 5, CancellationToken cancellationToken = default);
        Task<int> GetOverdueStagesCountAsync(CancellationToken cancellationToken = default);
        Task<List<StageDto>> GetStagesByInitStatusAsync(int isInitialized, int maxResults = 10, CancellationToken cancellationToken = default);
        Task<List<StageDto>> GetClosedStagesAsync(int maxResults = 10, CancellationToken cancellationToken = default);
        Task<List<StageDto>> GetUpcomingDeadlinesAsync(int daysAhead = 7, int maxResults = 10, CancellationToken cancellationToken = default);
        Task<StageDto?> GetStageByIdAsync(int stageId, CancellationToken cancellationToken = default);
        Task<List<StageDto>> SearchStagesByKeywordAsync(string keyword, int maxResults = 10, CancellationToken cancellationToken = default);
        Task<StageStatisticsDto> GetStageStatisticsAsync(CancellationToken cancellationToken = default);
        Task<List<StageDto>> GetAllStagesAsync(int maxResults = 10, CancellationToken cancellationToken = default);
    }
}
