using Microsoft.AspNetCore.Mvc;
using QuerySenseApp.Application.Evals;

namespace QuerySenseApp.Api.Controllers
{
    /// <summary>Runs the agent eval cases. Use it after changing a prompt, a model or a tool, or from CI.</summary>
    [ApiController]
    [Route("api/[controller]")]
    public class EvalsController : ControllerBase
    {
        private readonly EvalRunner _runner;

        public EvalsController(EvalRunner runner)
        {
            _runner = runner;
        }

        /// <summary>Lists the eval cases.</summary>
        [HttpGet("cases")]
        [ProducesResponseType(typeof(IReadOnlyList<EvalCase>), StatusCodes.Status200OK)]
        public IActionResult GetCases() => Ok(_runner.Cases);

        /// <summary>
        /// Runs all cases, or only the given ids. Calls the real LLM, so a full run can take minutes on a local model.
        /// With failOnError=true the response is 422 when any case fails, which suits CI.
        /// </summary>
        [HttpPost("run")]
        [ProducesResponseType(typeof(EvalRunResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(EvalRunResult), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> Run(
            [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] EvalRunRequest? request,
            [FromQuery] bool failOnError = false,
            CancellationToken cancellationToken = default)
        {
            var result = await _runner.RunAsync(request?.Ids, cancellationToken);
            return failOnError && !result.AllPassed ? UnprocessableEntity(result) : Ok(result);
        }
    }
}
