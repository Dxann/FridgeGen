using Microsoft.AspNetCore.Mvc;

namespace FridgeGen.API.Controllers;

public class CreateRecipeRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public int CookingTimeMinutes { get; set; }
    public int? CaloriesPerServing { get; set; }
    public int ServingsCount { get; set; } = 1;
    public string? IngredientIds { get; set; }
    public string? IngredientsJson { get; set; }
    public string? DescriptionType { get; set; }
    public string? TextDescription { get; set; }
    public string? StepsJson { get; set; }
}
