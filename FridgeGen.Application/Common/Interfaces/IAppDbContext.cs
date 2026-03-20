using FridgeGen.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Application.Common.Interfaces;

public interface IAppDbContext
{
    DbSet<User> Users { get; }
    DbSet<Recipe> Recipes { get; }
    DbSet<RecipeImage> RecipeImages { get; }
    DbSet<RecipeIngredient> RecipeIngredients { get; }
    DbSet<RecipeStep> RecipeSteps { get; }
    DbSet<Category> Categories { get; }
    DbSet<Product> Products { get; }
    DbSet<ProductCategory> ProductCategories { get; }
    DbSet<RecipeProduct> RecipeProducts { get; }
    DbSet<RecipeLike> RecipeLikes { get; }
    DbSet<FavoriteRecipe> FavoriteRecipes { get; }
    DbSet<RecipeView> RecipeViews { get; }
    DbSet<Subscription> Subscriptions { get; }
    DbSet<Banner> Banners { get; }
    DbSet<Notification> Notifications { get; }
    DbSet<RecipeComment> RecipeComments { get; }
    DbSet<RecipeCommentLike> RecipeCommentLikes { get; }
    DbSet<AdminUser> AdminUsers { get; }
    DbSet<SiteSetting> SiteSettings { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
