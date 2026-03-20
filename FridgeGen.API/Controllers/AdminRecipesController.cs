using FridgeGen.API.Middleware;
using FridgeGen.API.Attributes;
using FridgeGen.Application.Admin.Recipes.Commands.ApproveRecipe;
using FridgeGen.Application.Admin.Recipes.Commands.RejectRecipe;
using FridgeGen.Application.Admin.Recipes.Queries.GetRecipesForModeration;
using FridgeGen.Application.Admin.Recipes.Queries.GetRecipeDetails;
using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Globalization;

namespace FridgeGen.API.Controllers;

[ApiController]
[Route("api/admin/recipes")]
public class AdminRecipesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IAppDbContext _db;
    private readonly IFileStorage _fileStorage;

    private static async Task TrimNotificationsAsync(IAppDbContext db, Guid userId, int keepLast, CancellationToken ct)
    {
        var oldIds = await db.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Skip(keepLast)
            .Select(n => n.Id)
            .ToListAsync(ct);

        if (oldIds.Count == 0) return;

        db.Notifications.RemoveRange(db.Notifications.Where(n => oldIds.Contains(n.Id)));
        await db.SaveChangesAsync(ct);
    }

    public AdminRecipesController(IMediator mediator, IAppDbContext db, IFileStorage fileStorage)
    {
        _mediator = mediator;
        _db = db;
        _fileStorage = fileStorage;
    }

    [HttpGet("test")]
    public IActionResult Test()
    {
        return Ok(new { message = "AdminRecipesController works!" });
    }

    [HttpGet]
    public async Task<IActionResult> GetRecipes([FromQuery] AdminRecipesQueryParams queryParams, CancellationToken ct)
    {
        var query = _db.Recipes
            .AsNoTracking()
            .Include(r => r.Author)
            .Include(r => r.Images)
            .Include(r => r.Likes)
            .OrderByDescending(r => r.CreatedAt)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(queryParams.Status) && queryParams.Status != "all")
        {
            if (queryParams.Status == "pending")
                query = query.Where(r => r.Status == RecipeStatus.OnModeration);
            else if (queryParams.Status == "published")
                query = query.Where(r => r.Status == RecipeStatus.Published);
            else if (queryParams.Status == "rejected")
                query = query.Where(r => r.Status == RecipeStatus.Rejected);
        }

        if (!string.IsNullOrWhiteSpace(queryParams.Search))
        {
            var s = queryParams.Search.Trim();
            if (s.StartsWith("@"))
            {
                var u = s.TrimStart('@');
                query = query.Where(r => r.Author.UserName.Contains(u));
            }
            else
            {
                query = query.Where(r => r.Title.Contains(s) || (r.Description != null && r.Description.Contains(s)) || r.Author.UserName.Contains(s));
            }
        }

        if (queryParams.CategoryId.HasValue)
            query = query.Where(r => r.CategoryId == queryParams.CategoryId.Value);

        if (queryParams.AuthorId.HasValue)
            query = query.Where(r => r.AuthorId == queryParams.AuthorId.Value);

        var totalCount = await query.CountAsync(ct);
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)queryParams.PageSize));
        var page = Math.Max(1, queryParams.Page);

        var items = await query
            .Skip((page - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .Select(r => new
            {
                id = r.Id,
                title = r.Title,
                description = r.Description,
                authorId = r.AuthorId,
                authorName = r.Author.DisplayName ?? r.Author.UserName,
                status = r.Status,
                rejectionComment = r.RejectionComment,
                createdAt = r.CreatedAt,
                updatedAt = r.CreatedAt,
                imageUrl = r.Images.OrderBy(i => i.OrderIndex).Select(i => i.Url).FirstOrDefault(),
                categoriesCount = 1,
                likesCount = r.Likes.Count
            })
            .ToListAsync(ct);

        return Ok(new
        {
            recipes = items,
            totalCount,
            page,
            pageSize = queryParams.PageSize,
            totalPages
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetRecipeDetails(Guid id, CancellationToken ct)
    {
        var recipe = await _db.Recipes
            .AsNoTracking()
            .Include(r => r.Author)
            .Include(r => r.Category)
            .Include(r => r.Images)
            .Include(r => r.Ingredients).ThenInclude(i => i.Product)
            .Include(r => r.Steps)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

        if (recipe == null) return NotFound(new { error = "Recipe not found" });

        return Ok(new
        {
            id = recipe.Id,
            title = recipe.Title,
            description = recipe.Description,
            descriptionType = recipe.DescriptionType,
            textDescription = recipe.TextDescription,
            cookingTimeMinutes = recipe.CookingTimeMinutes,
            caloriesPerServing = recipe.CaloriesPerServing,
            servingsCount = recipe.ServingsCount,
            status = recipe.Status,
            rejectionComment = recipe.RejectionComment,
            createdAt = recipe.CreatedAt,
            publishedAt = recipe.PublishedAt,
            author = new
            {
                id = recipe.Author.Id,
                userName = recipe.Author.UserName,
                displayName = recipe.Author.DisplayName,
                avatarUrl = recipe.Author.AvatarUrl
            },
            category = new
            {
                id = recipe.Category.Id,
                name = recipe.Category.Name
            },
            imageUrls = recipe.Images.OrderBy(i => i.OrderIndex).Select(i => i.Url).ToList(),
            ingredients = recipe.Ingredients
                .OrderBy(i => i.OrderIndex)
                .Select(i => new
                {
                    productId = i.ProductId,
                    productName = i.Product != null ? i.Product.Name : null,
                    productUnit = i.Product != null ? i.Product.Unit : null,
                    productIconUrl = i.Product != null ? i.Product.IconUrl : null,
                    proposedName = i.ProposedName,
                    proposedUnit = i.ProposedUnit,
                    amount = i.Amount,
                    orderIndex = i.OrderIndex
                })
                .ToList(),
            steps = recipe.Steps
                .OrderBy(s => s.OrderIndex)
                .Select(s => new
                {
                    id = s.Id,
                    orderIndex = s.OrderIndex,
                    description = s.Description,
                    imageUrl = s.ImageUrl
                })
                .ToList()
        });
    }

    [HttpPost("{id}/approve")]
    public async Task<IActionResult> ApproveRecipe(Guid id, CancellationToken ct)
    {
        var recipe = await _db.Recipes
            .Include(r => r.Author)
            .Include(r => r.Ingredients)
            .FirstOrDefaultAsync(r => r.Id == id, ct);
        if (recipe == null) return NotFound(new { error = "Recipe not found" });

        // Auto-create products for proposed ingredients before publishing
        var proposed = recipe.Ingredients
            .Where(i => i.ProductId == null && !string.IsNullOrWhiteSpace(i.ProposedName))
            .ToList();

        if (proposed.Count > 0)
        {
            // Load all products once for matching by name+unit
            var existingProducts = await _db.Products.AsNoTracking().ToListAsync(ct);

            static string Norm(string s) => (s ?? string.Empty).Trim().ToLowerInvariant();

            foreach (var ing in proposed)
            {
                var name = ing.ProposedName!.Trim();
                var unit = (ing.ProposedUnit ?? string.Empty).Trim();

                // Try to find existing product with same name+unit
                var match = existingProducts.FirstOrDefault(p => Norm(p.Name) == Norm(name) && Norm(p.Unit) == Norm(unit));
                if (match != null)
                {
                    ing.ProductId = match.Id;
                    ing.ProposedName = null;
                    ing.ProposedUnit = null;
                    continue;
                }

                var product = new Product
                {
                    Id = Guid.NewGuid(),
                    Name = name,
                    Unit = unit,
                    IconUrl = null,
                    ProductCategoryId = null,
                    DisplayOrder = 0
                };

                _db.Products.Add(product);
                existingProducts.Add(product);

                ing.ProductId = product.Id;
                ing.ProposedName = null;
                ing.ProposedUnit = null;
            }
        }

        recipe.Status = RecipeStatus.Published;
        recipe.PublishedAt = DateTime.UtcNow;
        recipe.RejectionComment = null;

        _db.Notifications.Add(new Notification
        {
            Id = Guid.NewGuid(),
            UserId = recipe.AuthorId,
            Type = NotificationType.RecipePublished,
            Title = "Рецепт опубликован",
            Message = $"Ваш рецепт '{recipe.Title}' опубликован.",
            RelatedRecipeId = recipe.Id,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);

        await TrimNotificationsAsync(_db, recipe.AuthorId, 15, ct);

        return Ok(new { message = $"Рецепт {id} успешно опубликован" });
    }

    [HttpPost("{id}/reject")]
    public async Task<IActionResult> RejectRecipe(Guid id, [FromBody] RejectRecipeRequest request, CancellationToken ct)
    {
        var recipe = await _db.Recipes
            .Include(r => r.Author)
            .FirstOrDefaultAsync(r => r.Id == id, ct);
        if (recipe == null) return NotFound(new { error = "Recipe not found" });

        recipe.Status = RecipeStatus.Rejected;
        recipe.RejectionComment = request.Reason;

        _db.Notifications.Add(new Notification
        {
            Id = Guid.NewGuid(),
            UserId = recipe.AuthorId,
            Type = NotificationType.RecipeRejected,
            Title = "Рецепт отклонён",
            Message = string.IsNullOrWhiteSpace(request.Reason)
                ? $"Ваш рецепт '{recipe.Title}' отклонён модерацией."
                : $"Ваш рецепт '{recipe.Title}' отклонён. Причина: {request.Reason}",
            RelatedRecipeId = recipe.Id,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);

        await TrimNotificationsAsync(_db, recipe.AuthorId, 15, ct);

        return Ok(new
        {
            message = $"Рецепт {id} отклонен",
            reason = request.Reason,
            comment = $"Причина отклонения: {request.Reason}. Комментарий отправлен пользователю."
        });
    }

    [RequireAdminPermission(AdminPermission.EditContent)]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRecipe(Guid id, [FromBody] UpdateRecipeRequest request, CancellationToken ct)
    {
        // Load recipe normally (with tracking)
        var recipe = await _db.Recipes
            .FirstOrDefaultAsync(r => r.Id == id, ct);
            
        if (recipe == null) return NotFound(new { error = "Recipe not found" });

        // Update basic fields
        recipe.Title = request.Title;
        recipe.Description = request.Description;
        recipe.DescriptionType = request.DescriptionType.ToString();
        recipe.TextDescription = request.TextDescription;
        recipe.CookingTimeMinutes = request.CookingTimeMinutes ?? 0;
        recipe.CaloriesPerServing = request.CaloriesPerServing;
        recipe.ServingsCount = request.ServingsCount ?? 1;
        recipe.CategoryId = request.CategoryId;

        // Handle ingredients separately
        var existingIngredients = await _db.RecipeIngredients
            .Where(ri => ri.RecipeId == id)
            .ToListAsync(ct);

        // Remove all existing ingredients
        _db.RecipeIngredients.RemoveRange(existingIngredients);
        
        // Add all ingredients from request
        foreach (var ingredientRequest in request.Ingredients)
        {
            // Check if product exists
            var product = await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == ingredientRequest.ProductId, ct);
            if (product == null)
            {
                // Skip ingredients with deleted products
                continue;
            }
            
            // Add new ingredient
            _db.RecipeIngredients.Add(new RecipeIngredient
            {
                Id = Guid.NewGuid(),
                RecipeId = id,
                ProductId = ingredientRequest.ProductId,
                Amount = ingredientRequest.Amount.ToString(),
                OrderIndex = ingredientRequest.OrderIndex
            });
        }

        try
        {
            await _db.SaveChangesAsync(ct);
            return Ok(new { message = "Recipe updated successfully" });
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new
            {
                error = "Failed to update recipe",
                details = ex.InnerException?.Message ?? ex.Message
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to update recipe", details = ex.Message });
        }
    }

    [RequireAdminPermission(AdminPermission.EditContent)]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRecipe(Guid id, CancellationToken ct)
    {
        var recipe = await _db.Recipes
            .Include(r => r.Author)
            .Include(r => r.Images)
            .FirstOrDefaultAsync(r => r.Id == id, ct);
        if (recipe == null) return NotFound(new { error = "Recipe not found" });

        var imageUrls = recipe.Images.Select(i => i.Url).Where(u => !string.IsNullOrWhiteSpace(u)).ToList();

        // In case of future FK constraints / to keep DB clean
        _db.Notifications.RemoveRange(_db.Notifications.Where(n => n.RelatedRecipeId == recipe.Id));

        _db.RecipeImages.RemoveRange(_db.RecipeImages.Where(x => x.RecipeId == recipe.Id));
        _db.RecipeIngredients.RemoveRange(_db.RecipeIngredients.Where(x => x.RecipeId == recipe.Id));
        _db.RecipeSteps.RemoveRange(_db.RecipeSteps.Where(x => x.RecipeId == recipe.Id));
        _db.RecipeProducts.RemoveRange(_db.RecipeProducts.Where(x => x.RecipeId == recipe.Id));
        _db.RecipeLikes.RemoveRange(_db.RecipeLikes.Where(x => x.RecipeId == recipe.Id));
        _db.FavoriteRecipes.RemoveRange(_db.FavoriteRecipes.Where(x => x.RecipeId == recipe.Id));
        _db.RecipeViews.RemoveRange(_db.RecipeViews.Where(x => x.RecipeId == recipe.Id));

        _db.Notifications.Add(new Notification
        {
            Id = Guid.NewGuid(),
            UserId = recipe.AuthorId,
            Type = NotificationType.RecipeDeletedByAdmin,
            Title = "Рецепт удалён администратором",
            Message = $"Ваш рецепт '{recipe.Title}' был удалён администратором.",
            RelatedRecipeId = recipe.Id,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        });

        _db.Recipes.Remove(recipe);

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new
            {
                error = "Failed to delete recipe",
                details = ex.InnerException?.Message ?? ex.Message
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to delete recipe", details = ex.Message });
        }

        foreach (var url in imageUrls)
        {
            try { await _fileStorage.DeleteFileAsync(url, ct); } catch { }
        }

        await TrimNotificationsAsync(_db, recipe.AuthorId, 15, ct);

        return Ok(new { message = "Рецепт удалён" });
    }

    [RequireAdminPermission(AdminPermission.ModerateProfiles)]
    [HttpPost("{id}/ban-user")]
    public async Task<IActionResult> BanUserForRecipe(Guid id, [FromBody] BanUserForRecipeRequest request, CancellationToken ct)
    {
        var recipe = await _db.Recipes
            .AsNoTracking()
            .Include(r => r.Author)
            .FirstOrDefaultAsync(r => r.Id == id, ct);
        if (recipe == null) return NotFound(new { error = "Recipe not found" });

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == recipe.AuthorId, ct);
        if (user == null) return NotFound(new { error = "User not found" });

        user.IsBanned = true;

        var moderationRecipes = await _db.Recipes
            .Include(r => r.Images)
            .Where(r => r.AuthorId == user.Id && r.Status == RecipeStatus.OnModeration)
            .ToListAsync(ct);

        var deletedCount = 0;
        foreach (var r in moderationRecipes)
        {
            var imageUrls = r.Images.Select(i => i.Url).Where(u => !string.IsNullOrWhiteSpace(u)).ToList();

            _db.RecipeImages.RemoveRange(_db.RecipeImages.Where(x => x.RecipeId == r.Id));
            _db.RecipeIngredients.RemoveRange(_db.RecipeIngredients.Where(x => x.RecipeId == r.Id));
            _db.RecipeSteps.RemoveRange(_db.RecipeSteps.Where(x => x.RecipeId == r.Id));
            _db.RecipeProducts.RemoveRange(_db.RecipeProducts.Where(x => x.RecipeId == r.Id));
            _db.RecipeLikes.RemoveRange(_db.RecipeLikes.Where(x => x.RecipeId == r.Id));
            _db.FavoriteRecipes.RemoveRange(_db.FavoriteRecipes.Where(x => x.RecipeId == r.Id));
            _db.RecipeViews.RemoveRange(_db.RecipeViews.Where(x => x.RecipeId == r.Id));
            _db.Recipes.Remove(r);
            deletedCount++;

            foreach (var url in imageUrls)
            {
                try { await _fileStorage.DeleteFileAsync(url, ct); } catch { }
            }
        }

        _db.Notifications.Add(new Notification
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Type = NotificationType.UserBanned,
            Title = "Пользователь заблокирован",
            Message = string.IsNullOrWhiteSpace(request.Reason)
                ? "Ваш аккаунт был заблокирован администрацией."
                : $"Ваш аккаунт был заблокирован администрацией. Причина: {request.Reason}",
            RelatedUserId = user.Id,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync(ct);

        await TrimNotificationsAsync(_db, user.Id, 15, ct);

        return Ok(new { message = "Пользователь заблокирован", deletedModerationRecipes = deletedCount });
    }
}

public class AdminRecipesQueryParams
{
    public string? Status { get; set; } = "all";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Search { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? AuthorId { get; set; }
}

public record RejectRecipeRequest(string? Reason);

public record BanUserForRecipeRequest(string? Reason);

public record UpdateRecipeRequest(
    string Title,
    string Description,
    int DescriptionType,
    string? TextDescription,
    int? CookingTimeMinutes,
    int? CaloriesPerServing,
    int? ServingsCount,
    Guid CategoryId,
    List<UpdateIngredientRequest> Ingredients
);

public record UpdateIngredientRequest(
    string? Id,
    Guid ProductId,
    double Amount,
    int OrderIndex
);
