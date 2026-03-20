namespace FridgeGen.Domain.Entities;

public class RecipeStep
{
    public Guid Id { get; set; }
    public Guid RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
    public int OrderIndex { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
}
