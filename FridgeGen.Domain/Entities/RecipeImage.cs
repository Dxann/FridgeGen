namespace FridgeGen.Domain.Entities;

public class RecipeImage
{
    public Guid Id { get; set; }
    public Guid RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
    public string Url { get; set; } = string.Empty;
    public int OrderIndex { get; set; }
}
