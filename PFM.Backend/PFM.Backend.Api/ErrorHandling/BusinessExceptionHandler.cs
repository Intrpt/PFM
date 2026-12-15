using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PFM.Backend.Business.Exceptions;

namespace PFM.Backend.Api.ErrorHandling;

/// <summary>
/// Global handler that turns business exceptions into RFC 9457 problem details responses:
/// <see cref="NotFoundException"/> → 404, <see cref="ConflictException"/> → 409 and
/// <see cref="BusinessValidationException"/> and its subclasses → 400
/// with the invalid field in <c>errors</c>.
/// </summary>
/// <remarks>
/// Runs inside <c>app.UseExceptionHandler()</c>. Any other exception is left to the default handler,
/// which answers with a 500 problem details response.
/// </remarks>
public sealed class BusinessExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    /// <summary>
    /// Writes a problem details response if <paramref name="exception"/> is a known business exception.
    /// </summary>
    /// <returns><c>true</c> if the response was written; <c>false</c> to let the next handler try.</returns>
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        var problemDetails = CreateProblemDetails(exception);
        if (problemDetails is null)
        {
            return false;
        }

        httpContext.Response.StatusCode = problemDetails.Status!.Value;

        // The problem details service sets the content type (application/problem+json) and adds the traceId.
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails,
            Exception = exception
        });
    }

    private static ProblemDetails? CreateProblemDetails(Exception exception) => exception switch
    {
        NotFoundException => new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Resource not found",
            Detail = exception.Message
        },

        ConflictException => new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = "Conflict",
            Detail = exception.Message
        },

        // Same shape as the automatic [ApiController] validation responses: errors per field.
        BusinessValidationException validation => new ValidationProblemDetails(
            new Dictionary<string, string[]> { [validation.Field] = [validation.Message] })
        {
            Status = StatusCodes.Status400BadRequest,
            Detail = validation.Message
        },

        _ => null
    };
}
