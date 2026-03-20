namespace FridgeGen.Domain.Entities;

public class RecipeIngredient
{
    public Guid Id { get; set; }
    public Guid RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
    public Guid? ProductId { get; set; }
    public Product? Product { get; set; }
    public string? ProposedName { get; set; }
    public string? ProposedUnit { get; set; }
    public string Amount { get; set; } = string.Empty; // "200 г", "2 шт" etc
    public int OrderIndex { get; set; }
}
