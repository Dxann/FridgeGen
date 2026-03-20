using FridgeGen.API.Middleware;
using FridgeGen.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.API.Middleware;

public class MaintenanceModeMiddleware
{
    private readonly RequestDelegate _next;

    public MaintenanceModeMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IAppDbContext db)
    {
        var ct = context.RequestAborted;
        if (IsBypassedPath(context.Request.Path))
        {
            await _next(context);
            return;
        }

        var enabled = await GetBoolSetting(db, "MaintenanceModeEnabled", ct);
        if (!enabled)
        {
            await _next(context);
            return;
        }

        // Admin routes are controlled separately
        if (context.Request.Path.StartsWithSegments("/api/admin"))
        {
            await _next(context);
            return;
        }

        // Admin sessions should not be blocked
        if (context.GetAdminId().HasValue)
        {
            await _next(context);
            return;
        }

        var whitelistRaw = await GetStringSetting(db, "MaintenanceModeWhitelist", ct);
        var isWhitelisted = await IsWhitelistedUser(context, db, whitelistRaw, ct);

        if (isWhitelisted)
        {
            await _next(context);
            return;
        }

        var message = await GetStringSetting(db, "MaintenanceModeMessage", ct);
        if (string.IsNullOrWhiteSpace(message))
        {
            message = "На сайте проводятся технические работы. В скором времени работа сайта будет возобновлена. Все для вашего удобства пользования нашим сайтом.";
        }

        context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { error = "maintenance", message }, ct);
    }

    private static bool IsBypassedPath(PathString path)
    {
        if (path.StartsWithSegments("/health")) return true;
        if (path.StartsWithSegments("/uploads")) return true;
        if (path.StartsWithSegments("/swagger")) return true;
        if (path.StartsWithSegments("/api/auth")) return true;
        if (path.StartsWithSegments("/api/sitesettings/maintenance")) return true;
        if (path.StartsWithSegments("/api/sitesettings/user-agreement-url")) return true;
        return false;
    }

    private static async Task<bool> GetBoolSetting(IAppDbContext db, string key, CancellationToken ct)
    {
        var v = await db.SiteSettings.AsNoTracking().Where(s => s.Key == key).Select(s => s.Value).FirstOrDefaultAsync(ct);
        return string.Equals(v, "true", StringComparison.OrdinalIgnoreCase) || v == "1";
    }

    private static async Task<string?> GetStringSetting(IAppDbContext db, string key, CancellationToken ct)
    {
        return await db.SiteSettings.AsNoTracking().Where(s => s.Key == key).Select(s => s.Value).FirstOrDefaultAsync(ct);
    }

    private static async Task<bool> IsWhitelistedUser(HttpContext context, IAppDbContext db, string? whitelistRaw, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(whitelistRaw)) return false;

        var userId = context.GetUserId();
        if (!userId.HasValue) return false;

        var userName = await db.Users.AsNoTracking().Where(u => u.Id == userId.Value).Select(u => u.UserName).FirstOrDefaultAsync(ct);
        if (string.IsNullOrWhiteSpace(userName)) return false;

        var normalized = NormalizeUserName(userName);
        foreach (var line in whitelistRaw.Split(new[] { '\r', '\n', ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
        {
            if (NormalizeUserName(line) == normalized) return true;
        }

        return false;
    }

    private static string NormalizeUserName(string input)
    {
        var s = input.Trim();
        if (s.StartsWith("@")) s = s[1..];
        return s.ToLowerInvariant();
    }
}
