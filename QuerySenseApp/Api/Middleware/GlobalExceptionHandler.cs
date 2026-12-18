using Microsoft.AspNetCore.Diagnostics;
using QuerySenseApp.Application.Agent;

namespace QuerySenseApp.Api.Middleware
{
    /// <summary>
    /// Centralized exception handler so controllers do not repeat try/catch boilerplate.
    /// </summary>
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
            {
                httpContext.Response.StatusCode = 499;
                return true;
            }

            var (statusCode, message) = exception switch
            {
                HttpRequestException httpEx => (
                    StatusCodes.Status502BadGateway,
                    $"Error communicating with LLM service: {httpEx.Message}"),
                _ => (
                    StatusCodes.Status500InternalServerError,
                    $"An unexpected error occurred: {exception.Message}")
            };

            _logger.LogError(exception, "Unhandled exception on {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(new AgentQueryResponse
            {
                Success = false,
                Message = message,
                Timestamp = DateTime.UtcNow
            }, cancellationToken);

            return true;
        }
    }
}
