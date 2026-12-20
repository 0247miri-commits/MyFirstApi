using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using Service;
using Entities;

namespace MyApiProject
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class RatingMiddleware
    {
        private readonly RequestDelegate _next;
        private  IRatingBL _ratingBl;
        public RatingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext, IRatingBL ratingService)
        {

            Rating rating = new Rating
            {
                host = httpContext.Request.Host.ToString(),
                method = httpContext.Request.Method,
                path = httpContext.Request.Path.ToString(),
                referer = httpContext.Request.Headers.Referer.ToString(),
                user_agent = httpContext.Request.Headers.UserAgent.ToString(),
                record_date = DateTime.Now
            };
            // If the http request does'nt contain api we deliver it to the next middleware
            if (!rating.path.Contains("/api"))
            {
                await _next(httpContext);
                return;
            }

            await ratingService.EnterRatingToSystem(rating);

            await _next(httpContext);

        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class RatingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRatingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RatingMiddleware>();
        }
    }
}
