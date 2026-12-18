using System.ComponentModel;
using Microsoft.SemanticKernel;
using QuerySenseApp.Application.Stages;

namespace QuerySenseApp.Infrastructure.AI
{
    /// <summary>
    /// Functions the LLM can call. This class only describes them for the model;
    /// all queries and business rules live in <see cref="IStageRepository"/>.
    /// </summary>
    public class StagePlugin
    {
        private readonly IStageRepository _repository;

        public StagePlugin(IStageRepository repository)
        {
            _repository = repository;
        }

        [KernelFunction("GetOverdueStages")]
        [Description("Retrieves overdue stages: stages that are not closed and whose days used exceed the calculated days allowed, ordered by earliest deadline first. Defaults to top 5 results.")]
        public Task<List<StageDto>> GetOverdueStages([Description("Maximum number of overdue stages to return (default 5, max 50)")] int maxResults = 5)
            => _repository.GetOverdueStagesAsync(maxResults);

        [KernelFunction("GetStagesByStatus")]
        [Description("Retrieves stages filtered by initialization status. Defaults to top 10 results.")]
        public Task<List<StageDto>> GetStagesByInitStatus(
            [Description("Filter by initialization status (0 = not initialized, 1 = initialized)")] int isInitialized,
            [Description("Maximum number of stages to return (default 10, max 50)")] int maxResults = 10)
            => _repository.GetStagesByInitStatusAsync(isInitialized, maxResults);

        [KernelFunction("GetOverdueStagesCount")]
        [Description("Returns the total count of overdue (not closed) stages")]
        public Task<int> GetOverdueStagesCount()
            => _repository.GetOverdueStagesCountAsync();

        [KernelFunction("GetClosedStages")]
        [Description("Retrieves closed stages (cases) where close date is set, ordered by most recently closed first. Defaults to top 10 results.")]
        public Task<List<StageDto>> GetClosedStages([Description("Maximum number of closed stages to return (default 10, max 50)")] int maxResults = 10)
            => _repository.GetClosedStagesAsync(maxResults);

        [KernelFunction("GetUpcomingDeadlines")]
        [Description("Retrieves open stages with upcoming deadlines within the next N days. Defaults to top 10 results.")]
        public Task<List<StageDto>> GetUpcomingDeadlines(
            [Description("Number of days ahead from today to look for upcoming deadlines (default 7)")] int daysAhead = 7,
            [Description("Maximum number of upcoming cases to return (default 10, max 50)")] int maxResults = 10)
            => _repository.GetUpcomingDeadlinesAsync(daysAhead, maxResults);

        [KernelFunction("GetStageById")]
        [Description("Retrieves detailed information for a specific stage by its unique record number (StaRecno)")]
        public Task<StageDto?> GetStageById([Description("The unique numeric ID (StaRecno) of the stage")] int stageId)
            => _repository.GetStageByIdAsync(stageId);

        [KernelFunction("SearchStagesByKeyword")]
        [Description("Searches stages whose title or notes contain the specified keyword")]
        public Task<List<StageDto>> SearchStagesByKeyword(
            [Description("Keyword or phrase to search in stage titles and notes")] string keyword,
            [Description("Maximum number of matching stages to return (default 10, max 50)")] int maxResults = 10)
            => _repository.SearchStagesByKeywordAsync(keyword, maxResults);

        [KernelFunction("GetStageStatistics")]
        [Description("Returns high-level aggregate counts of all stages (total, open, overdue, closed, upcoming in next 7 days, initialized, uninitialized)")]
        public Task<StageStatisticsDto> GetStageStatistics()
            => _repository.GetStageStatisticsAsync();

        [KernelFunction("GetAllStages")]
        [Description("Retrieves stages ordered by deadline date, capped by maxResults to keep responses concise")]
        public Task<List<StageDto>> GetAllStages([Description("Maximum number of stages to return (default 10, max 50)")] int maxResults = 10)
            => _repository.GetAllStagesAsync(maxResults);
    }
}
