using CreditNotifier.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace CreditNotifier.Api.Exceptions
{
    public class ApiExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var notFound = exception is CustomerNotFoundException or TemplateNotFoundException;
            var status = notFound ? StatusCodes.Status404NotFound : StatusCodes.Status500InternalServerError;

            httpContext.Response.StatusCode = status;
            return await problemDetails.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails =
                {
                    Status = status,
                    Title = notFound ? "Not found" : "Server error",
                    Detail = notFound ? exception.Message : "Unexpected error."
                }
            });
        }
    }
}
