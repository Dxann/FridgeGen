namespace FridgeGen.Domain.Entities;

public class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public string? IconUrl { get; set; }
    public Guid? ProductCategoryId { get; set; }
    public ProductCategory ProductCategory { get; set; } = null!;
    public int DisplayOrder { get; set; }

    public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
    public ICollection<RecipeProduct> RecipeProducts { get; set; } = new List<RecipeProduct>();
}
