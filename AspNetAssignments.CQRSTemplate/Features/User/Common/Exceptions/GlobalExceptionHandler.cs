using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace AspNetAssignments.CQRSTemplate.Features.User.Common.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var problemDetails = new ProblemDetails
            {
                Instance = httpContext.Request.Path
            };

            if (exception is ValidationException validationException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                problemDetails.Title = "Error validation data";
                problemDetails.Status = StatusCodes.Status400BadRequest;
                problemDetails.Extensions["error"] = validationException.Message;
            }
            else if(exception is InvalidOperationException invalidOperationException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
                problemDetails.Title = "Conflict in buisness logic";
                problemDetails.Detail = invalidOperationException.Message;
                problemDetails.Status = StatusCodes.Status409Conflict;
            }
            else
            {
                return false;
            }
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
            return true;
        }
    }
}
