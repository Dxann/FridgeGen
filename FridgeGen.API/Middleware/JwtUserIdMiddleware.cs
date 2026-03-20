using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace FridgeGen.API.Middleware;

public class JwtUserIdMiddleware
{
    private readonly RequestDelegate _next;

    public JwtUserIdMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var sub = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? context.User?.FindFirst("sub")?.Value;
        if (!string.IsNullOrEmpty(sub) && Guid.TryParse(sub, out var userId))
            context.Items["UserId"] = userId;
        await _next(context);
    }
}

public static class JwtUserIdMiddlewareExtensions
{
    public static IApplicationBuilder UseJwtUserId(this IApplicationBuilder app) => app.UseMiddleware<JwtUserIdMiddleware>();
}

public static class HttpContextExtensions
{
    public static Guid? GetUserId(this HttpContext context)
    {
        if (context.Items.TryGetValue("UserId", out var v) && v is Guid g) return g;
        var sub = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? context.User?.FindFirst("sub")?.Value;
        return Guid.TryParse(sub, out var id) ? id : null;
    }
}
