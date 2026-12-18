using Microsoft.AspNetCore.Mvc;
using QuerySenseApp.Application.Agent;
using QuerySenseApp.Application.Briefing;

namespace QuerySenseApp.Api.Controllers
{
    /// <summary>
    /// AI agent endpoints. Unexpected errors (LLM unreachable, etc.) are turned into
    /// JSON responses by GlobalExceptionHandler, so actions contain no try/catch.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AiAgentController : ControllerBase
    {
        private readonly IStageAgentService _agentService;
        private readonly IBriefingStore _briefingStore;
        private readonly IBriefingRunner _briefingRunner;
        private readonly ILogger<AiAgentController> _logger;

        public AiAgentController(IStageAgentService agentService, IBriefingStore briefingStore, IBriefingRunner briefingRunner, ILogger<AiAgentController> logger)
        {
            _agentService = agentService;
            _briefingStore = briefingStore;
            _briefingRunner = briefingRunner;
            _logger = logger;
        }

        /// <summary>Returns LLM provider configuration status and all Kernel plugin functions discoverable by the AI agent.</summary>
        [HttpGet("status")]
        [ProducesResponseType(typeof(AgentStatusResponse), StatusCodes.Status200OK)]
        public ActionResult<AgentStatusResponse> GetStatus() => Ok(_agentService.GetStatus());

        /// <summary>Ask a natural language question about cases/stages. The agent selects and invokes the plugin functions.</summary>
        [HttpPost("ask")]
        [ProducesResponseType(typeof(AgentQueryResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(AgentQueryResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(AgentQueryResponse), StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<AgentQueryResponse>> AskQuestion([FromBody] AgentQueryRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Question))
            {
                return BadRequest(new AgentQueryResponse { Success = false, Message = "Question cannot be empty." });
            }

            _logger.LogInformation("Processing AI agent query: {Question}", request.Question);
            var result = await _agentService.AskAsync(request.Question, request.ConversationId, cancellationToken);
            return result.Success ? Ok(result) : StatusCode(StatusCodes.Status503ServiceUnavailable, result);
        }

        /// <summary>Generates an AI-analyzed executive summary of current cases, overdue items, upcoming deadlines, and recommendations.</summary>
        [HttpGet("summary")]
        [ProducesResponseType(typeof(AgentQueryResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(AgentQueryResponse), StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<AgentQueryResponse>> GetSummary(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Generating AI agent case summary report");
            var result = await _agentService.GetSummaryAsync(cancellationToken);
            return result.Success ? Ok(result) : StatusCode(StatusCodes.Status503ServiceUnavailable, result);
        }

        /// <summary>Multi-turn chat. Supports server-managed ConversationId memory or client-supplied History.</summary>
        [HttpPost("chat")]
        [ProducesResponseType(typeof(AgentQueryResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(AgentQueryResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(AgentQueryResponse), StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<AgentQueryResponse>> Chat([FromBody] AgentChatRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new AgentQueryResponse { Success = false, Message = "Message cannot be empty." });
            }

            _logger.LogInformation("Processing AI agent chat message (ConversationId: {ConversationId})", request.ConversationId);
            var result = await _agentService.ChatAsync(request, cancellationToken);
            return result.Success ? Ok(result) : StatusCode(StatusCodes.Status503ServiceUnavailable, result);
        }

        /// <summary>Agent mode: the agent plans, calls several functions and returns the answer plus the step trace.</summary>
        [HttpPost("agent")]
        [ProducesResponseType(typeof(AgentQueryResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(AgentQueryResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(AgentQueryResponse), StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<AgentQueryResponse>> RunAgent([FromBody] AgentRunRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Goal))
            {
                return BadRequest(new AgentQueryResponse { Success = false, Message = "Goal cannot be empty." });
            }

            var result = await _agentService.RunAgentAsync(request.Goal, cancellationToken);
            return result.Success ? Ok(result) : StatusCode(StatusCodes.Status503ServiceUnavailable, result);
        }

        /// <summary>Returns the most recent daily briefing, or 404 if none has run yet.</summary>
        [HttpGet("briefing/latest")]
        [ProducesResponseType(typeof(BriefingRecord), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetLatestBriefing()
        {
            var latest = _briefingStore.Latest;
            return latest is null
                ? NotFound(new { success = false, message = "No briefing has been generated yet." })
                : Ok(latest);
        }

        /// <summary>Generates a briefing now (the same job the daily schedule runs).</summary>
        [HttpPost("briefing/run")]
        [ProducesResponseType(typeof(BriefingRecord), StatusCodes.Status200OK)]
        public async Task<IActionResult> RunBriefing(CancellationToken cancellationToken)
            => Ok(await _briefingRunner.RunAsync(cancellationToken));

        /// <summary>Clears stored server-side conversation history for the given conversationId.</summary>
        [HttpDelete("conversations/{conversationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult ClearConversation(string conversationId)
        {
            return _agentService.ClearConversation(conversationId)
                ? Ok(new { success = true, message = $"Conversation '{conversationId}' cleared." })
                : NotFound(new { success = false, message = $"Conversation '{conversationId}' was not found." });
        }
    }
}
