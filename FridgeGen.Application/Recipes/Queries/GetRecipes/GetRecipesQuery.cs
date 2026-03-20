using FridgeGen.Application.DTOs;
using MediatR;

namespace FridgeGen.Application.Recipes.Queries.GetRecipes;

public record GetRecipesQuery : IRequest<GetRecipesResponse>
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 6;
    public string? Search { get; init; }
    public Guid? CategoryId { get; init; }
    public List<Guid>? ProductIds { get; init; }
    public int? MaxCalories { get; init; }
    public int? MaxCookingTimeMinutes { get; init; }
    public string SortBy { get; init; } = "Likes"; // Likes, Newest
    public Guid? CurrentUserId { get; init; }
}

public record GetRecipesResponse
{
    public List<RecipeCardDto> Recipes { get; init; } = new();
    public int TotalCount { get; init; }
    public bool HasMore { get; init; }
}
