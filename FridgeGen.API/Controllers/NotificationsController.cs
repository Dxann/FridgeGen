using FridgeGen.API.Middleware;
using FridgeGen.Application.Notifications.Queries.GetNotifications;
using FridgeGen.Application.Common.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IAppDbContext _db;

    public NotificationsController(IMediator mediator, IAppDbContext db)
    {
        _mediator = mediator;
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetNotifications([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();
        var result = await _mediator.Send(new GetNotificationsQuery(userId.Value, page, pageSize), ct);
        return Ok(result);
    }

    [HttpPost("{id:guid}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken ct = default)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();

        var n = await _db.Notifications.FindAsync(new object?[] { id }, ct);
        if (n == null || n.UserId != userId.Value) return NotFound();

        if (!n.IsRead)
        {
            n.IsRead = true;
            await _db.SaveChangesAsync(ct);
        }

        return Ok();
    }

    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken ct = default)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();

        await _db.Notifications
            .Where(n => n.UserId == userId.Value && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true), ct);

        return Ok();
    }

    [HttpDelete("clear")]
    public async Task<IActionResult> ClearAll(CancellationToken ct = default)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();

        var hasUnread = await _db.Notifications.AnyAsync(n => n.UserId == userId.Value && !n.IsRead, ct);
        if (hasUnread)
            return BadRequest(new { error = "Нельзя очистить уведомления, пока есть непрочитанные" });

        await _db.Notifications.Where(n => n.UserId == userId.Value).ExecuteDeleteAsync(ct);
        return Ok();
    }
}
