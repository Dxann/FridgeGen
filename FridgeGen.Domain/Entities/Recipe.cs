namespace FridgeGen.Domain.Entities;

public enum RecipeStatus
{
    OnModeration = 0,
    Published = 1,
    Rejected = 2
}

public class Recipe
{
    public Guid Id { get; set; }
    public Guid AuthorId { get; set; }
    public User Author { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CookingTimeMinutes { get; set; }
    public int? CaloriesPerServing { get; set; }
    public int ServingsCount { get; set; } = 1;
    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public RecipeStatus Status { get; set; }
    public string? RejectionComment { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    
    // Новые поля для описания
    public string DescriptionType { get; set; } = "step";
    public string? TextDescription { get; set; }

    public ICollection<RecipeImage> Images { get; set; } = new List<RecipeImage>();
    public ICollection<RecipeIngredient> Ingredients { get; set; } = new List<RecipeIngredient>();
    public ICollection<RecipeProduct> RecipeProducts { get; set; } = new List<RecipeProduct>();
    public ICollection<RecipeLike> Likes { get; set; } = new List<RecipeLike>();
    public ICollection<FavoriteRecipe> FavoritedBy { get; set; } = new List<FavoriteRecipe>();
    public ICollection<RecipeView> Views { get; set; } = new List<RecipeView>();
    public ICollection<RecipeStep> Steps { get; set; } = new List<RecipeStep>();
}
