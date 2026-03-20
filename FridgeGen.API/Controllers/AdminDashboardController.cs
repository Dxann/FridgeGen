using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.API.Controllers;

[ApiController]
[Route("api/admin/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly IAppDbContext _db;

    public DashboardController(IAppDbContext db)
    {
        _db = db;
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats(CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var from = now.AddDays(-7);

        var totalUsers = await _db.Users.CountAsync(ct);
        var bannedUsers = await _db.Users.CountAsync(u => u.IsBanned, ct);

        var totalRecipes = await _db.Recipes.CountAsync(ct);
        var pendingRecipes = await _db.Recipes.CountAsync(r => r.Status == RecipeStatus.OnModeration, ct);
        var publishedRecipes = await _db.Recipes.CountAsync(r => r.Status == RecipeStatus.Published, ct);

        var totalLikes = await _db.RecipeLikes.CountAsync(ct);
        var recentRegistrations = await _db.Users.CountAsync(u => u.CreatedAt >= from, ct);
        var recentRecipes = await _db.Recipes.CountAsync(r => r.CreatedAt >= from, ct);

        return Ok(new
        {
            totalUsers,
            totalRecipes,
            pendingRecipes,
            publishedRecipes,
            bannedUsers,
            totalLikes,
            recentRegistrations,
            recentRecipes,
            recentLikes = 0,
            lastUpdated = now,
            recentActivity = Array.Empty<object>()
        });
    }
}
