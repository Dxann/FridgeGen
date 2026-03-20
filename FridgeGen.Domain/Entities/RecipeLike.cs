namespace FridgeGen.Domain.Entities;

public class RecipeLike
{
    public Guid RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
}
