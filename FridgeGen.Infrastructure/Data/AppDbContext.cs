using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Infrastructure.Data;

public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<RecipeImage> RecipeImages => Set<RecipeImage>();
    public DbSet<RecipeIngredient> RecipeIngredients => Set<RecipeIngredient>();
    public DbSet<RecipeStep> RecipeSteps => Set<RecipeStep>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<RecipeProduct> RecipeProducts => Set<RecipeProduct>();
    public DbSet<RecipeLike> RecipeLikes => Set<RecipeLike>();
    public DbSet<FavoriteRecipe> FavoriteRecipes => Set<FavoriteRecipe>();
    public DbSet<RecipeView> RecipeViews => Set<RecipeView>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<Banner> Banners => Set<Banner>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<RecipeComment> RecipeComments => Set<RecipeComment>();
    public DbSet<RecipeCommentLike> RecipeCommentLikes => Set<RecipeCommentLike>();
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
