using FridgeGen.Application.SiteSettings.Queries.GetSetting;
using FridgeGen.Application.Common.Interfaces;
using FridgeGen.API.Middleware;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SiteSettingsController : ControllerBase
{
    private readonly IMediator _mediator;

    private readonly IAppDbContext _db;

    public SiteSettingsController(IMediator mediator, IAppDbContext db)
    {
        _mediator = mediator;
        _db = db;
    }

    [HttpGet("user-agreement-url")]
    public async Task<IActionResult> GetUserAgreementUrl(CancellationToken ct)
    {
        var url = await _mediator.Send(new GetSiteSettingQuery("UserAgreementUrl"), ct);
        return Ok(new { url = url ?? "https://fridgegen.ru/agreement" });
    }

    [HttpGet("maintenance")]
    public async Task<IActionResult> GetMaintenance(CancellationToken ct)
    {
        var enabled = await _db.SiteSettings.AsNoTracking()
            .Where(s => s.Key == "MaintenanceModeEnabled")
            .Select(s => s.Value)
            .FirstOrDefaultAsync(ct);

        var isEnabled = string.Equals(enabled, "true", StringComparison.OrdinalIgnoreCase) || enabled == "1";

        var message = await _db.SiteSettings.AsNoTracking()
            .Where(s => s.Key == "MaintenanceModeMessage")
            .Select(s => s.Value)
            .FirstOrDefaultAsync(ct);

        if (string.IsNullOrWhiteSpace(message))
        {
            message = "На сайте проводятся технические работы. В скором времени работа сайта будет возобновлена. Все для вашего удобства пользования нашим сайтом.";
        }

        var allowed = false;
        if (!isEnabled)
        {
            allowed = true;
        }
        else
        {
            var userId = HttpContext.GetUserId();
            if (userId.HasValue)
            {
                var whitelist = await _db.SiteSettings.AsNoTracking()
                    .Where(s => s.Key == "MaintenanceModeWhitelist")
                    .Select(s => s.Value)
                    .FirstOrDefaultAsync(ct);

                if (!string.IsNullOrWhiteSpace(whitelist))
                {
                    var userName = await _db.Users.AsNoTracking()
                        .Where(u => u.Id == userId.Value)
                        .Select(u => u.UserName)
                        .FirstOrDefaultAsync(ct);

                    if (!string.IsNullOrWhiteSpace(userName))
                    {
                        var normalized = NormalizeUserName(userName);
                        foreach (var part in whitelist.Split(new[] { '\r', '\n', ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            if (NormalizeUserName(part) == normalized)
                            {
                                allowed = true;
                                break;
                            }
                        }
                    }
                }
            }
        }

        return Ok(new { enabled = isEnabled, message, allowed });
    }

    private static string NormalizeUserName(string input)
    {
        var s = input.Trim();
        if (s.StartsWith("@")) s = s[1..];
        return s.ToLowerInvariant();
    }
}
