using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Host.Common
{
    // Turns unhandled domain/application failures into ProblemDetails responses.
    public sealed class ProblemDetailsExceptionHandler(IProblemDetailsService problemService)
        : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var (status, title, detail) = exception switch
            {
                InvalidOperationException when exception.Message.Contains("was not found", StringComparison.OrdinalIgnoreCase)
                    => (StatusCodes.Status404NotFound, "Not found", exception.Message),

                // Domain rules and state machine violations carry their reason in the message.
                InvalidOperationException
                    => (StatusCodes.Status409Conflict, "Business rule violation", exception.Message),

                // Invalid input values coming from the client.
                ArgumentException
                    => (StatusCodes.Status400BadRequest, "Invalid input", exception.Message),

                NotSupportedException
                    => (StatusCodes.Status400BadRequest, "Unsupported operation", exception.Message),

                _ => (StatusCodes.Status500InternalServerError,
                    "Unexpected error",
                    "An unexpected error occurred. See the application logs for details.")
            };

            httpContext.Response.StatusCode = status;

            return await problemService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ProblemDetails
                {
                    Type = $"https://httpstatuses.com/{status}",
                    Title = title,
                    Status = status,
                    Detail = detail
                }
            });
        }
    }
}
