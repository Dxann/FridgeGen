namespace FridgeGen.Domain.Entities;

public class Category
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IconUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsCalorieCalculator { get; set; }

    public ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
}
