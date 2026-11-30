using CardActionsService.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CardActionsService.Exceptions;

public class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
    HttpContext httpContext,
    Exception exception,
    CancellationToken cancellationToken)
    {
        if (exception is OperationCanceledException && 
            httpContext.RequestAborted.IsCancellationRequested)
        {
            return false;
        }

        ProblemDetails problemDetails;

        if (exception is ExternalServiceException ex)
        {
            logger.LogError(ex, "External service error: {ErrorCode}", ex.ErrorCode);

            problemDetails = new ProblemDetails
            {
                Status = ex.StatusCode,
                Title = ex.Title,
                Detail = ex.Message
            };

            problemDetails.Extensions["errorCode"] = ex.ErrorCode;
        }        
        else
        {
            logger.LogError(exception, "Unexpected error occurred.");

            problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Internal Server Error",
                Detail = "An unexpected error occurred."
            };
        }

        httpContext.Response.StatusCode = problemDetails.Status!.Value;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            cancellationToken);

        return true;
    }
}