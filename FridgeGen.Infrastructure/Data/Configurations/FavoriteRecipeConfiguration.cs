using FridgeGen.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FridgeGen.Infrastructure.Data.Configurations;

public class FavoriteRecipeConfiguration : IEntityTypeConfiguration<FavoriteRecipe>
{
    public void Configure(EntityTypeBuilder<FavoriteRecipe> b)
    {
        b.ToTable("FavoriteRecipes");
        b.HasKey(x => new { x.RecipeId, x.UserId });
        b.HasOne(x => x.Recipe).WithMany(x => x.FavoritedBy).HasForeignKey(x => x.RecipeId);
        b.HasOne(x => x.User).WithMany(x => x.Favorites).HasForeignKey(x => x.UserId);
    }
}
