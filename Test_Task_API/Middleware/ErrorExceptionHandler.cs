using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;


namespace Test_Task_API.Middleware
{
    public class ErrorExceptionHandler(IProblemDetailsService _problemDetails) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var status = exception switch
            {
                ValidationException ex => StatusCodes.Status400BadRequest,
                _=>StatusCodes.Status500InternalServerError
            };
            httpContext.Response.StatusCode = status;
            var problem = new ProblemDetails
            {
                Title = exception.GetType().Name,
                Status=status,
                Detail=exception.Message
            };
            httpContext.Response.ContentType = "application/problem+json";

            await _problemDetails.WriteAsync(new ProblemDetailsContext 
            { 
                HttpContext = httpContext,
                ProblemDetails = problem,
                Exception = exception
            });

            return true;
        }
    }
}
