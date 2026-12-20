using Microsoft.AspNetCore.Mvc;

namespace MyApiProject
{
    // Catches any unhandled exception in the pipeline, logs it once and returns 500 instead of a broken response
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext, ILogger<ErrorHandlingMiddleware> logger)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Unhandled exception for {Method} {Path}",
                    httpContext.Request.Method, httpContext.Request.Path);

                // אם חלק מהתשובה כבר נשלח ללקוח, אי אפשר לשנות את קוד הסטטוס
                if (httpContext.Response.HasStarted)
                    throw;

                await WriteServerErrorAsync(httpContext);
            }
        }

        private static async Task WriteServerErrorAsync(HttpContext httpContext)
        {
            httpContext.Response.Clear();
            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "An unexpected error occurred."
            });
        }
    }

    public static class ErrorHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseErrorHandlingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ErrorHandlingMiddleware>();
        }
    }
}
