using FridgeGen.Application.Common.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.API.Controllers;

[ApiController]
[Route("api/admin/users")]
public class AdminUsersController : ControllerBase
{
    private readonly IAppDbContext _db;

    public AdminUsersController(IAppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] bool? isBanned = null,
        CancellationToken ct = default)
    {
        var query = _db.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(u =>
                u.UserName.Contains(s) ||
                u.Email.Contains(s) ||
                (u.DisplayName != null && u.DisplayName.Contains(s)));
        }

        if (isBanned.HasValue)
            query = query.Where(u => u.IsBanned == isBanned.Value);

        var totalCount = await query.CountAsync(ct);
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        page = Math.Max(1, page);

        var users = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new
            {
                id = u.Id,
                userName = u.UserName,
                displayName = u.DisplayName,
                email = u.Email,
                avatarUrl = u.AvatarUrl,
                bio = u.Bio,
                isBanned = u.IsBanned,
                isDeleted = u.IsDeleted,
                createdAt = u.CreatedAt,
                lastLoginAt = u.LastLoginAt,
                recipesCount = _db.Recipes.Count(r => r.AuthorId == u.Id),
                likesCount = _db.RecipeLikes.Count(l => l.UserId == u.Id),
                followersCount = _db.Subscriptions.Count(su => su.FollowingId == u.Id),
                subscriptionsCount = _db.Subscriptions.Count(su => su.SubscriberId == u.Id)
            })
            .ToListAsync(ct);

        return Ok(new { users, totalCount, page, pageSize, totalPages });
    }

    [HttpPost("{id}/ban")]
    public async Task<IActionResult> BanUser(Guid id, [FromBody] BanUserRequest request, CancellationToken ct)
    {
        var user = await _db.Users.FindAsync(new object?[] { id }, ct);
        if (user == null) return NotFound(new { error = "User not found" });

        user.IsBanned = true;
        await _db.SaveChangesAsync(ct);
        return Ok(new { message = $"Пользователь {id} успешно заблокирован", reason = request.Reason });
    }

    [HttpPost("{id}/unban")]
    public async Task<IActionResult> UnbanUser(Guid id, CancellationToken ct)
    {
        var user = await _db.Users.FindAsync(new object?[] { id }, ct);
        if (user == null) return NotFound(new { error = "User not found" });

        user.IsBanned = false;
        await _db.SaveChangesAsync(ct);
        return Ok(new { message = $"Пользователь {id} успешно разблокирован" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(Guid id, CancellationToken ct)
    {
        var user = await _db.Users.FindAsync(new object?[] { id }, ct);
        if (user == null) return NotFound(new { error = "User not found" });

        user.IsDeleted = true;
        await _db.SaveChangesAsync(ct);
        return Ok(new { message = $"Пользователь {id} успешно удален" });
    }
}

public record BanUserRequest(string Reason, bool Permanent = false);
