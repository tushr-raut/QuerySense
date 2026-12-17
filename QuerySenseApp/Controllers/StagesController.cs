using Microsoft.AspNetCore.Mvc;
using QuerySenseApp.Models;
using QuerySenseApp.Repositories;
using QuerySenseApp.Services;

namespace QuerySenseApp.Controllers
{
    /// <summary>
    /// Plain REST access to stage data. Errors are handled by GlobalExceptionHandler.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class StagesController : ControllerBase
    {
        private readonly IStageRepository _repository;
        private readonly IStageAgentService _agentService;
        private readonly ILogger<StagesController> _logger;

        public StagesController(IStageRepository repository, IStageAgentService agentService, ILogger<StagesController> logger)
        {
            _repository = repository;
            _agentService = agentService;
            _logger = logger;
        }

        /// <summary>Ask a natural language question about stages using the Semantic Kernel agent.</summary>
        [HttpPost("ask")]
        [ProducesResponseType(typeof(AgentQueryResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(AgentQueryResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(AgentQueryResponse), StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<AgentQueryResponse>> AskSemanticQuery([FromBody] AgentQueryRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Question))
            {
                return BadRequest(new AgentQueryResponse { Success = false, Message = "Question cannot be empty." });
            }

            _logger.LogInformation("Processing natural language case query: {Question}", request.Question);
            var result = await _agentService.AskAsync(request.Question, request.ConversationId, cancellationToken);
            return result.Success ? Ok(result) : StatusCode(StatusCodes.Status503ServiceUnavailable, result);
        }

        /// <summary>Gets all overdue stages (deadline passed and not closed).</summary>
        [HttpGet("overdue")]
        public async Task<ActionResult<ApiResponse<List<StageDto>>>> GetOverdueCases(CancellationToken ct)
            => Ok(ToResponse(await _repository.GetOverdueStagesAsync(maxResults: 0, ct), "overdue stages"));

        /// <summary>Gets the number of overdue stages.</summary>
        [HttpGet("overdue/count")]
        public async Task<ActionResult<ApiResponse<int>>> GetOverdueCasesCount(CancellationToken ct)
        {
            var count = await _repository.GetOverdueStagesCountAsync(ct);
            return Ok(new ApiResponse<int> { Success = true, Message = $"{count} overdue stages", Data = count });
        }

        /// <summary>Gets stages by initialization status (0 = not initialized, 1 = initialized).</summary>
        [HttpGet("by-init-status")]
        public async Task<ActionResult<ApiResponse<List<StageDto>>>> GetStagesByInitStatus([FromQuery] int isInitialized, CancellationToken ct)
            => Ok(ToResponse(await _repository.GetStagesByInitStatusAsync(isInitialized, maxResults: 0, ct), "stages"));

        /// <summary>Gets closed stages, most recently closed first.</summary>
        [HttpGet("closed")]
        public async Task<ActionResult<ApiResponse<List<StageDto>>>> GetClosedCases(CancellationToken ct)
            => Ok(ToResponse(await _repository.GetClosedStagesAsync(maxResults: 0, ct), "closed stages"));

        /// <summary>Gets open stages whose deadline falls within the next N days.</summary>
        [HttpGet("upcoming-deadlines")]
        public async Task<ActionResult<ApiResponse<List<StageDto>>>> GetUpcomingDeadlines([FromQuery] int daysAhead = 7, CancellationToken ct = default)
            => Ok(ToResponse(await _repository.GetUpcomingDeadlinesAsync(daysAhead, maxResults: 0, ct), "upcoming deadlines"));

        /// <summary>Gets all stages ordered by deadline.</summary>
        [HttpGet("all")]
        public async Task<ActionResult<ApiResponse<List<StageDto>>>> GetAllStages(CancellationToken ct)
            => Ok(ToResponse(await _repository.GetAllStagesAsync(maxResults: 0, ct), "stages"));

        /// <summary>Gets aggregate counts for all stages.</summary>
        [HttpGet("statistics")]
        public async Task<ActionResult<ApiResponse<StageStatisticsDto>>> GetStatistics(CancellationToken ct)
        {
            var stats = await _repository.GetStageStatisticsAsync(ct);
            return Ok(new ApiResponse<StageStatisticsDto> { Success = true, Message = "Stage statistics", Data = stats });
        }

        private static ApiResponse<List<StageDto>> ToResponse(List<StageDto> rows, string what) => new()
        {
            Success = true,
            Message = $"Retrieved {rows.Count} {what}",
            Data = rows
        };
    }

    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
    }
}
