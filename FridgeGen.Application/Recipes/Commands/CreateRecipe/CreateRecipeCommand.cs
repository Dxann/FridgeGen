using MediatR;

namespace FridgeGen.Application.Recipes.Commands.CreateRecipe;

public record CreateRecipeCommand : IRequest<CreateRecipeResult>
{
    public Guid AuthorId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int CookingTimeMinutes { get; init; }
    public int? CaloriesPerServing { get; init; }
    public int ServingsCount { get; init; } = 1;
    public Guid CategoryId { get; init; }
    public List<string> ImageUrls { get; init; } = new();
    public List<IngredientInput> Ingredients { get; init; } = new();
    public List<Guid> ProductIds { get; init; } = new();
    public string DescriptionType { get; init; } = "step";
    public string? TextDescription { get; init; }
    public List<RecipeStepDto> Steps { get; init; } = new();
}

public record IngredientInput
{
    public Guid? ProductId { get; init; }
    public string Amount { get; init; } = string.Empty;
    public string? ProposedName { get; init; }
    public string? ProposedUnit { get; init; }
}

public record RecipeStepDto
{
    public string Description { get; init; } = string.Empty;
}

public record CreateRecipeResult(bool Success, Guid? RecipeId, string? Error);
