using FridgeGen.API.Middleware;
using FridgeGen.Application.Recipes.Commands.Subscribe;
using FridgeGen.Application.Recipes.Commands.LikeRecipe;
using FridgeGen.Application.Recipes.Commands.RecordView;
using FridgeGen.Application.Recipes.Commands.ToggleFavorite;
using FridgeGen.Application.Recipes.Commands.CreateRecipe;
using FridgeGen.Application.Recipes.Queries.GetRecipeById;
using FridgeGen.Application.Recipes.Queries.GetRecipes;
using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Text.Json;

namespace FridgeGen.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecipesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IAppDbContext _db;
    private readonly IFileStorage _fileStorage;

    public RecipesController(IMediator mediator, IAppDbContext db, IFileStorage fileStorage)
    {
        _mediator = mediator;
        _db = db;
        _fileStorage = fileStorage;
    }

    [HttpGet]
    public async Task<IActionResult> GetRecipes([FromQuery] int page = 1, [FromQuery] int pageSize = 6, [FromQuery] string? search = null,
        [FromQuery] Guid? categoryId = null, [FromQuery] string? productIds = null, [FromQuery] int? maxCalories = null,
        [FromQuery] int? maxCookingTime = null, [FromQuery] string sortBy = "Likes", CancellationToken ct = default)
    {
        var productIdList = string.IsNullOrEmpty(productIds) ? null : 
    productIds.Split(',').Where(x => Guid.TryParse(x, out _)).Select(Guid.Parse).ToList();
        var userId = HttpContext.GetUserId();
        var result = await _mediator.Send(new GetRecipesQuery
        {
            Page = page,
            PageSize = pageSize,
            Search = search,
            CategoryId = categoryId,
            ProductIds = productIdList,
            MaxCalories = maxCalories,
            MaxCookingTimeMinutes = maxCookingTime,
            SortBy = sortBy,
            CurrentUserId = userId
        }, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetRecipe(Guid id, CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();
        var recipe = await _mediator.Send(new GetRecipeByIdQuery(id, userId), ct);
        if (recipe == null) return NotFound();
        await _mediator.Send(new RecordRecipeViewCommand(id, userId), ct);
        return Ok(recipe);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateRecipe([FromBody] CreateRecipeRequest request, CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();

        var ingredients = new List<IngredientInput>();
        if (!string.IsNullOrWhiteSpace(request.IngredientsJson))
        {
            try
            {
                var items = JsonSerializer.Deserialize<List<IngredientJsonItem>>(
                    request.IngredientsJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                ) ?? new List<IngredientJsonItem>();

                ingredients = items
                    .Select(x => new IngredientInput
                    {
                        ProductId = x.ProductId != Guid.Empty ? x.ProductId : null,
                        ProposedName = string.IsNullOrWhiteSpace(x.ProposedName) ? null : x.ProposedName.Trim(),
                        ProposedUnit = string.IsNullOrWhiteSpace(x.ProposedUnit) ? null : x.ProposedUnit.Trim(),
                        Amount = (x.Amount ?? string.Empty).Trim()
                    })
                    .ToList();
            }
            catch (JsonException)
            {
                return BadRequest(new { error = "Некорректный формат ingredientsJson" });
            }
        }
        else
        {
            var ingredientIds = request.IngredientIds?.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => Guid.TryParse(x.Trim(), out var guid) ? guid : Guid.Empty)
                .Where(x => x != Guid.Empty)
                .ToList() ?? new List<Guid>();

            ingredients = ingredientIds
                .Select(id => new IngredientInput { ProductId = id, Amount = string.Empty })
                .ToList();
        }

        var steps = new List<RecipeStepDto>();
        if (request.DescriptionType == "step" && !string.IsNullOrEmpty(request.StepsJson))
        {
            try
            {
                steps = System.Text.Json.JsonSerializer.Deserialize<List<RecipeStepDto>>(
                    request.StepsJson,
                    new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                ) ?? new List<RecipeStepDto>();
            }
            catch (System.Text.Json.JsonException)
            {
                return BadRequest(new { error = "Некорректный формат stepsJson" });
            }
        }

        var command = new CreateRecipeCommand
        {
            AuthorId = userId.Value,
            Title = request.Title,
            Description = request.Description,
            CategoryId = request.CategoryId,
            CookingTimeMinutes = request.CookingTimeMinutes,
            CaloriesPerServing = request.CaloriesPerServing.HasValue && request.CaloriesPerServing.Value > 0
                ? request.CaloriesPerServing
                : null,
            ServingsCount = request.ServingsCount > 0 ? request.ServingsCount : 1,
            ImageUrls = new List<string>(),
            Ingredients = ingredients,
            DescriptionType = request.DescriptionType ?? "step",
            TextDescription = request.TextDescription,
            Steps = steps
        };

        var result = await _mediator.Send(command, ct);
        
        if (result.Success)
            return Ok(new { recipeId = result.RecipeId });
        
        Console.WriteLine($"CreateRecipe error: {result.Error}");
        return BadRequest(new { error = result.Error });
    }

    [Authorize]
    [HttpPost("{id:guid}/images")]
    public async Task<IActionResult> UploadRecipeImages(Guid id, [FromForm] UploadRecipeImagesRequest request, CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();

        var recipe = await _db.Recipes.Include(r => r.Images).FirstOrDefaultAsync(r => r.Id == id, ct);
        if (recipe == null) return NotFound(new { error = "Recipe not found" });
        if (recipe.AuthorId != userId.Value) return Forbid();

        var files = request.Images?.ToList() ?? new List<IFormFile>();
        if (files.Count == 0) return BadRequest(new { error = "No images provided" });

        foreach (var file in files)
        {
            if (!IsAllowedImage(file))
                return BadRequest(new { error = "Неверный формат изображения. Разрешены: jpg, jpeg, png, webp, heic, heif" });
            if (file.Length > 10 * 1024 * 1024)
                return BadRequest(new { error = "Файл слишком большой. Максимум 10MB" });
        }

        var orderStart = recipe.Images.Count == 0 ? 0 : recipe.Images.Max(i => i.OrderIndex) + 1;
        foreach (var (file, idx) in files.Select((f, i) => (f, i)))
        {
            var url = await _fileStorage.SaveFileAsync(file.OpenReadStream(), file.FileName, "recipes", ct);
            _db.RecipeImages.Add(new RecipeImage
            {
                Id = Guid.NewGuid(),
                RecipeId = recipe.Id,
                Url = url,
                OrderIndex = orderStart + idx
            });
        }

        await _db.SaveChangesAsync(ct);

        var urls = await _db.RecipeImages
            .AsNoTracking()
            .Where(i => i.RecipeId == recipe.Id)
            .OrderBy(i => i.OrderIndex)
            .Select(i => i.Url)
            .ToListAsync(ct);
        return Ok(new { imageUrls = urls });
    }

    [Authorize]
    [HttpPost("{id:guid}/steps/{orderIndex:int}/image")]
    public async Task<IActionResult> UploadStepImage(Guid id, int orderIndex, [FromForm] UploadStepImageRequest request, CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();
        if (request.Image == null) return BadRequest(new { error = "Файл не выбран" });
        if (!IsAllowedImage(request.Image))
            return BadRequest(new { error = "Неверный формат изображения. Разрешены: jpg, jpeg, png, webp, heic, heif" });
        if (request.Image.Length > 10 * 1024 * 1024)
            return BadRequest(new { error = "Файл слишком большой. Максимум 10MB" });

        var recipe = await _db.Recipes.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id, ct);
        if (recipe == null) return NotFound(new { error = "Recipe not found" });
        if (recipe.AuthorId != userId.Value) return Forbid();

        var step = await _db.RecipeSteps.FirstOrDefaultAsync(s => s.RecipeId == id && s.OrderIndex == orderIndex, ct);
        if (step == null) return NotFound(new { error = "Step not found" });

        var oldUrl = step.ImageUrl;
        var url = await _fileStorage.SaveFileAsync(request.Image.OpenReadStream(), request.Image.FileName, "recipe-steps", ct);
        step.ImageUrl = url;
        await _db.SaveChangesAsync(ct);

        if (!string.IsNullOrWhiteSpace(oldUrl))
        {
            try { await _fileStorage.DeleteFileAsync(oldUrl, ct); } catch { }
        }

        return Ok(new { imageUrl = url });
    }

    private static bool IsAllowedImage(IFormFile file)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        return ext is ".jpg" or ".jpeg" or ".png" or ".webp" or ".heic" or ".heif";
    }

    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteRecipe(Guid id, CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();

        var recipe = await _db.Recipes
            .Include(r => r.Images)
            .FirstOrDefaultAsync(r => r.Id == id, ct);
        if (recipe == null) return NotFound(new { error = "Recipe not found" });
        if (recipe.AuthorId != userId.Value) return Forbid();

        var imageUrls = recipe.Images.Select(i => i.Url).Where(u => !string.IsNullOrWhiteSpace(u)).ToList();

        _db.RecipeImages.RemoveRange(_db.RecipeImages.Where(x => x.RecipeId == recipe.Id));
        _db.RecipeIngredients.RemoveRange(_db.RecipeIngredients.Where(x => x.RecipeId == recipe.Id));
        _db.RecipeSteps.RemoveRange(_db.RecipeSteps.Where(x => x.RecipeId == recipe.Id));
        _db.RecipeProducts.RemoveRange(_db.RecipeProducts.Where(x => x.RecipeId == recipe.Id));
        _db.RecipeLikes.RemoveRange(_db.RecipeLikes.Where(x => x.RecipeId == recipe.Id));
        _db.FavoriteRecipes.RemoveRange(_db.FavoriteRecipes.Where(x => x.RecipeId == recipe.Id));
        _db.RecipeViews.RemoveRange(_db.RecipeViews.Where(x => x.RecipeId == recipe.Id));
        _db.Recipes.Remove(recipe);

        await _db.SaveChangesAsync(ct);

        foreach (var url in imageUrls)
        {
            try { await _fileStorage.DeleteFileAsync(url, ct); } catch { }
        }

        return Ok(new { message = "Рецепт удалён" });
    }

    [Authorize]
    [HttpPost("{id:guid}/like")]
    public async Task<IActionResult> Like(Guid id, CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();
        await _mediator.Send(new LikeRecipeCommand(id, userId.Value), ct);
        return Ok();
    }

    [Authorize]
    [HttpPost("{id:guid}/favorite")]
    public async Task<IActionResult> ToggleFavorite(Guid id, CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();
        await _mediator.Send(new ToggleFavoriteCommand(id, userId.Value), ct);
        return Ok();
    }

    [Authorize]
    [HttpPost("{id:guid}/subscribe")]
    public async Task<IActionResult> SubscribeToAuthor(Guid id, [FromQuery] Guid authorId, CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();
        await _mediator.Send(new SubscribeCommand(userId.Value, authorId), ct);
        return Ok();
    }
}

public class UploadStepImageRequest
{
    public IFormFile? Image { get; set; }
}

public record IngredientJsonItem
{
    public Guid ProductId { get; init; }
    public string? Amount { get; init; }
    public string? ProposedName { get; init; }
    public string? ProposedUnit { get; init; }
}

public class UploadRecipeImagesRequest
{
    public IFormFile[]? Images { get; set; }

    [FromForm(Name = "images")]
    public IFormFile[]? ImagesLegacy
    {
        get => Images;
        set
        {
            if (Images == null || Images.Length == 0)
                Images = value;
        }
    }
}
