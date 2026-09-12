using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace DevHabit.Api.Middleware;

public class GlobalExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    =>
        problemDetailsService.TryWriteAsync(new ProblemDetailsContext()
        {
            HttpContext =  httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Title =  "Internal Server Error",
                Detail =  "An Error Occurred While Processing Your Request,Please Try Again.",
            }
        });

    
}
