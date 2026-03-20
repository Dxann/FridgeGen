using FridgeGen.API.Middleware;
using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Text.RegularExpressions;

namespace FridgeGen.API.Controllers;

[ApiController]
[Route("api/recipes/{recipeId:guid}/comments")]
public class RecipeCommentsController : ControllerBase
{
    private readonly IAppDbContext _db;

    public RecipeCommentsController(IAppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Get(Guid recipeId, [FromQuery] string sort = "new", CancellationToken ct = default)
    {
        var currentUserId = HttpContext.GetUserId();

        var exists = await _db.Recipes.AsNoTracking().AnyAsync(r => r.Id == recipeId, ct);
        if (!exists) return NotFound(new { error = "Recipe not found" });

        var baseQuery = _db.RecipeComments
            .AsNoTracking()
            .Where(c => c.RecipeId == recipeId);

        var topLevel = baseQuery
            .Where(c => c.ParentCommentId == null)
            .Select(c => new
            {
                c.Id,
                c.Text,
                c.CreatedAt,
                c.UserId,
                user = new
                {
                    id = c.User.Id,
                    userName = c.User.UserName,
                    displayName = c.User.DisplayName,
                    avatarUrl = c.User.AvatarUrl
                },
                repliesCount = baseQuery.Count(r => r.ParentCommentId == c.Id),
                likesCount = _db.RecipeCommentLikes.Count(l => l.CommentId == c.Id),
                isLikedByCurrentUser = currentUserId.HasValue && _db.RecipeCommentLikes.Any(l => l.CommentId == c.Id && l.UserId == currentUserId.Value)
            });

        topLevel = sort switch
        {
            "old" => topLevel.OrderBy(x => x.CreatedAt),
            "popular" => topLevel.OrderByDescending(x => x.likesCount).ThenByDescending(x => x.CreatedAt),
            _ => topLevel.OrderByDescending(x => x.CreatedAt)
        };

        var top = await topLevel.Take(200).ToListAsync(ct);

        var topIds = top.Select(x => (Guid)x.Id).ToList();
        var replies = await baseQuery
            .Where(c => c.ParentCommentId != null && topIds.Contains(c.ParentCommentId.Value))
            .OrderBy(c => c.CreatedAt)
            .Select(c => new
            {
                c.Id,
                c.Text,
                c.CreatedAt,
                c.UserId,
                c.ParentCommentId,
                user = new
                {
                    id = c.User.Id,
                    userName = c.User.UserName,
                    displayName = c.User.DisplayName,
                    avatarUrl = c.User.AvatarUrl
                }
            })
            .ToListAsync(ct);

        var repliesByParent = replies.GroupBy(r => r.ParentCommentId!.Value).ToDictionary(g => g.Key, g => g.ToList());

        var result = top.Select(c => new
        {
            id = c.Id,
            text = c.Text,
            createdAt = c.CreatedAt,
            userId = c.UserId,
            user = c.user,
            repliesCount = c.repliesCount,
            likesCount = c.likesCount,
            isLikedByCurrentUser = c.isLikedByCurrentUser,
            replies = repliesByParent.TryGetValue(c.Id, out var list)
                ? list.Cast<object>().ToList()
                : new List<object>()
        }).ToList();

        return Ok(new { comments = result, totalCount = await baseQuery.CountAsync(ct) });
    }

    [Authorize]
    [HttpPost("{commentId:guid}/like")]
    public async Task<IActionResult> ToggleLike(Guid recipeId, Guid commentId, CancellationToken ct = default)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();

        var comment = await _db.RecipeComments.AsNoTracking().FirstOrDefaultAsync(c => c.Id == commentId && c.RecipeId == recipeId, ct);
        if (comment == null) return NotFound(new { error = "Comment not found" });

        var exists = await _db.RecipeCommentLikes.AnyAsync(l => l.CommentId == commentId && l.UserId == userId.Value, ct);
        if (exists)
            _db.RecipeCommentLikes.RemoveRange(_db.RecipeCommentLikes.Where(l => l.CommentId == commentId && l.UserId == userId.Value));
        else
            _db.RecipeCommentLikes.Add(new RecipeCommentLike { CommentId = commentId, UserId = userId.Value, CreatedAt = DateTime.UtcNow });

        await _db.SaveChangesAsync(ct);

        var likesCount = await _db.RecipeCommentLikes.CountAsync(l => l.CommentId == commentId, ct);
        return Ok(new { likesCount, isLikedByCurrentUser = !exists });
    }

    public record CreateCommentRequest(string Text, Guid? ParentCommentId);

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(Guid recipeId, [FromBody] CreateCommentRequest request, CancellationToken ct = default)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();

        var recipe = await _db.Recipes.AsNoTracking().FirstOrDefaultAsync(r => r.Id == recipeId, ct);
        if (recipe == null) return NotFound(new { error = "Recipe not found" });

        var text = (request.Text ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(text)) return BadRequest(new { error = "Комментарий пустой" });
        if (text.Length > 1500) return BadRequest(new { error = "Комментарий слишком длинный" });

        if (ContainsLink(text)) return BadRequest(new { error = "Ссылки запрещены" });
        var forbidden = await LoadForbiddenWordsAsync(ct);
        if (ContainsForbiddenWords(text, forbidden)) return BadRequest(new { error = "Сообщение содержит запрещенные слова" });

        Guid? parentId = request.ParentCommentId;
        if (parentId.HasValue)
        {
            var parent = await _db.RecipeComments
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == parentId.Value && c.RecipeId == recipeId, ct);
            if (parent == null) return NotFound(new { error = "Parent comment not found" });
            if (parent.ParentCommentId != null) return BadRequest(new { error = "Нельзя отвечать на ответ" });
        }

        var cmt = new RecipeComment
        {
            Id = Guid.NewGuid(),
            RecipeId = recipeId,
            UserId = userId.Value,
            ParentCommentId = parentId,
            Text = text,
            CreatedAt = DateTime.UtcNow
        };

        _db.RecipeComments.Add(cmt);

        if (parentId == null)
        {
            var authorId = recipe.AuthorId;
            if (authorId != userId.Value)
            {
                _db.Notifications.Add(new Notification
                {
                    Id = Guid.NewGuid(),
                    UserId = authorId,
                    Type = NotificationType.RecipeCommented,
                    Title = "Новый комментарий",
                    Message = "К вашему рецепту оставили комментарий",
                    RelatedRecipeId = recipeId,
                    RelatedUserId = userId.Value,
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException pg && pg.SqlState == "42P01")
        {
            return StatusCode(500, new
            {
                error = "Комментарии временно недоступны: не применены миграции базы данных",
                details = pg.MessageText
            });
        }
        catch (DbUpdateException ex)
        {
            return StatusCode(500, new
            {
                error = "Не удалось сохранить комментарий",
                details = ex.InnerException?.Message ?? ex.Message
            });
        }

        return Ok(new { id = cmt.Id });
    }

    private static bool ContainsLink(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return false;
        if (Regex.IsMatch(text, "https?://", RegexOptions.IgnoreCase)) return true;
        if (Regex.IsMatch(text, "\\bwww\\.", RegexOptions.IgnoreCase)) return true;
        if (Regex.IsMatch(text, "\\b[a-z0-9-]+\\.(ru|com|net|org|io|dev|app|info)\\b", RegexOptions.IgnoreCase)) return true;
        return false;
    }

    private async Task<List<string>> LoadForbiddenWordsAsync(CancellationToken ct)
    {
        var raw = await _db.SiteSettings
            .AsNoTracking()
            .Where(s => s.Key == "ForbiddenWords")
            .Select(s => s.Value)
            .FirstOrDefaultAsync(ct);

        if (string.IsNullOrWhiteSpace(raw)) return new List<string>();

        return raw
            .Split(new[] { '\n', '\r', ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static bool ContainsForbiddenWords(string text, List<string> forbidden)
    {
        if (string.IsNullOrWhiteSpace(text)) return false;
        if (forbidden == null || forbidden.Count == 0) return false;

        foreach (var w in forbidden)
        {
            if (text.Contains(w, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }
}
