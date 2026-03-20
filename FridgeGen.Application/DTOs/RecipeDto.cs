using FridgeGen.Domain.Entities;

namespace FridgeGen.Application.DTOs;

public record RecipeCardDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int CookingTimeMinutes { get; init; }
    public int? CaloriesPerServing { get; init; }
    public int ServingsCount { get; init; }
    public RecipeStatus Status { get; init; }
    public int LikesCount { get; init; }
    public int CommentsCount { get; init; }
    public int ViewsCount { get; init; }
    public bool IsLikedByCurrentUser { get; init; }
    public bool IsInFavorites { get; init; }
    public List<string> ImageUrls { get; init; } = new();
    public AuthorDto Author { get; init; } = null!;
    public bool IsSubscribedToAuthor { get; init; }
    public int IngredientsCount { get; init; }
    public List<IngredientDto> Ingredients { get; init; } = new();
    public Guid CategoryId { get; init; }
    public string CategoryName { get; init; } = string.Empty;
}

public record AuthorDto
{
    public Guid Id { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string? DisplayName { get; init; }
    public string? AvatarUrl { get; init; }
}

public record RecipeDetailDto : RecipeCardDto
{
    public string FullDescription { get; init; } = string.Empty;

    public string DescriptionType { get; init; } = "step";
    public string? TextDescription { get; init; }
    public List<RecipeStepViewDto> Steps { get; init; } = new();
}

public record RecipeStepViewDto
{
    public int OrderIndex { get; init; }
    public string Description { get; init; } = string.Empty;
    public string? ImageUrl { get; init; }
}

public record IngredientDto
{
    public Guid? ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public string? ProductIconUrl { get; init; }
    public string ProductUnit { get; init; } = string.Empty;
    public string Amount { get; init; } = string.Empty;
}
