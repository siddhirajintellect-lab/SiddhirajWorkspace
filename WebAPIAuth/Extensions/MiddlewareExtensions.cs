using WebAPIAuth.Middleware;

namespace WebAPIAuth.Extensions;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseRequestResponseLogging(
        this IApplicationBuilder app)
    {
        return app.UseMiddleware<RequestResponseLoggingMiddleware>();
    }
}