using FridgeGen.API.Middleware;
using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SubscriptionsController : ControllerBase
{
    private readonly IAppDbContext _db;

    public SubscriptionsController(IAppDbContext db)
    {
        _db = db;
    }

    [HttpGet("following")]
    public async Task<IActionResult> GetFollowing(CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();

        var following = await _db.Users
            .Where(u => _db.Subscriptions.Any(s => s.SubscriberId == userId.Value && s.FollowingId == u.Id))
            .Select(u => new
            {
                id = u.Id,
                userName = u.UserName,
                displayName = u.DisplayName,
                avatarUrl = u.AvatarUrl,
                followersCount = _db.Subscriptions.Count(s => s.FollowingId == u.Id)
            })
            .ToListAsync(ct);

        return Ok(following);
    }

    [HttpGet("feed")]
    public async Task<IActionResult> GetFeed([FromQuery] int page = 1, [FromQuery] int size = 20, CancellationToken ct = default)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();

        var followingIds = await _db.Subscriptions
            .Where(s => s.SubscriberId == userId.Value)
            .Select(s => s.FollowingId)
            .ToListAsync(ct);

        if (!followingIds.Any())
            return Ok(new { recipes = new object[0], hasMore = false });

        var recipes = await _db.Recipes
            .Where(r => followingIds.Contains(r.AuthorId) && r.Status == RecipeStatus.Published)
            .OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(r => new
            {
                id = r.Id,
                title = r.Title,
                description = r.Description,
                cookingTimeMinutes = r.CookingTimeMinutes,
                caloriesPerServing = r.CaloriesPerServing,
                servingsCount = r.ServingsCount,
                status = r.Status,
                likesCount = _db.RecipeLikes.Count(l => l.RecipeId == r.Id),
                commentsCount = _db.RecipeComments.Count(c => c.RecipeId == r.Id),
                viewsCount = _db.RecipeViews.Count(v => v.RecipeId == r.Id),
                isLikedByCurrentUser = _db.RecipeLikes.Any(l => l.RecipeId == r.Id && l.UserId == userId.Value),
                isInFavorites = _db.FavoriteRecipes.Any(f => f.RecipeId == r.Id && f.UserId == userId.Value),
                imageUrls = _db.RecipeImages.Where(i => i.RecipeId == r.Id).Select(i => i.Url).ToList(),
                author = new
                {
                    id = r.Author.Id,
                    userName = r.Author.UserName,
                    displayName = r.Author.DisplayName,
                    avatarUrl = r.Author.AvatarUrl
                },
                isSubscribedToAuthor = true,
                ingredientsCount = _db.RecipeIngredients.Count(i => i.RecipeId == r.Id),
                categoryName = r.Category.Name
            })
            .ToListAsync(ct);

        var hasMore = recipes.Count == size;

        return Ok(new { recipes, hasMore });
    }
}
