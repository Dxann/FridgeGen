using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Application.Recipes.Commands.CreateRecipe;

public class CreateRecipeCommandHandler : IRequestHandler<CreateRecipeCommand, CreateRecipeResult>
{
    private readonly IAppDbContext _db;

    public CreateRecipeCommandHandler(IAppDbContext db) => _db = db;

    public async Task<CreateRecipeResult> Handle(CreateRecipeCommand request, CancellationToken cancellationToken)
    {
        var categoryExists = await _db.Categories.AnyAsync(c => c.Id == request.CategoryId, cancellationToken);
        if (!categoryExists)
            return new CreateRecipeResult(false, null, "Категория не найдена");

        var recipe = new Recipe
        {
            Id = Guid.NewGuid(),
            AuthorId = request.AuthorId,
            Title = request.Title,
            Description = request.Description,
            CookingTimeMinutes = request.CookingTimeMinutes,
            CaloriesPerServing = request.CaloriesPerServing,
            ServingsCount = request.ServingsCount,
            CategoryId = request.CategoryId,
            Status = RecipeStatus.OnModeration,
            CreatedAt = DateTime.UtcNow,
            DescriptionType = request.DescriptionType,
            TextDescription = request.TextDescription
        };

        _db.Recipes.Add(recipe);

        // Добавляем изображения
        for (var i = 0; i < request.ImageUrls.Count; i++)
        {
            _db.RecipeImages.Add(new RecipeImage
            {
                Id = Guid.NewGuid(),
                RecipeId = recipe.Id,
                Url = request.ImageUrls[i],
                OrderIndex = i
            });
        }

        // Добавляем ингредиенты
        for (var i = 0; i < request.Ingredients.Count; i++)
        {
            var ing = request.Ingredients[i];

            var hasProductId = ing.ProductId.HasValue && ing.ProductId.Value != Guid.Empty;
            var hasProposed = !string.IsNullOrWhiteSpace(ing.ProposedName);
            if (!hasProductId && !hasProposed)
                continue;

            _db.RecipeIngredients.Add(new RecipeIngredient
            {
                Id = Guid.NewGuid(),
                RecipeId = recipe.Id,
                ProductId = hasProductId ? ing.ProductId : null,
                ProposedName = hasProductId ? null : ing.ProposedName?.Trim(),
                ProposedUnit = hasProductId ? null : ing.ProposedUnit?.Trim(),
                Amount = (ing.Amount ?? string.Empty).Trim(),
                OrderIndex = i
            });
        }

        // Добавляем продукты
        foreach (var productId in request.ProductIds ?? new List<Guid>())
        {
            _db.RecipeProducts.Add(new RecipeProduct { RecipeId = recipe.Id, ProductId = productId });
        }

        // Добавляем шаги если пошаговое описание
        if (request.DescriptionType == "step")
        {
            for (var i = 0; i < request.Steps.Count; i++)
            {
                var step = request.Steps[i];
                _db.RecipeSteps.Add(new RecipeStep
                {
                    Id = Guid.NewGuid(),
                    RecipeId = recipe.Id,
                    OrderIndex = i,
                    Description = step.Description
                });
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
        return new CreateRecipeResult(true, recipe.Id, null);
    }
}
