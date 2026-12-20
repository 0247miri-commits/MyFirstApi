using Entities;
using Service;

namespace MyApiProject
{
    // Records every API request (host, method, path, referer, user agent) in the Rating table
    public class RatingMiddleware
    {
        private readonly RequestDelegate _next;

        public RatingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext, IRatingService ratingService)
        {
            // בקשות שאינן ל-API (דפים סטטיים, Swagger) לא נרשמות
            if (httpContext.Request.Path.StartsWithSegments("/api"))
                await ratingService.RecordRating(CreateRating(httpContext.Request));

            await _next(httpContext);
        }

        private static Rating CreateRating(HttpRequest request) => new()
        {
            host = request.Host.ToString(),
            method = request.Method,
            path = request.Path.ToString(),
            referer = request.Headers.Referer.ToString(),
            user_agent = request.Headers.UserAgent.ToString(),
            record_date = DateTime.Now
        };
    }

    public static class RatingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRatingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RatingMiddleware>();
        }
    }
}
