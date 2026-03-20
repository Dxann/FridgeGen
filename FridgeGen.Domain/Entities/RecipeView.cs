namespace FridgeGen.Domain.Entities;

public class RecipeView
{
    public Guid Id { get; set; }
    public Guid RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
    public Guid? UserId { get; set; }
    public DateTime ViewedAt { get; set; }
}
