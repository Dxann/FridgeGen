using FridgeGen.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FridgeGen.Infrastructure.Data.Configurations;

public class RecipeLikeConfiguration : IEntityTypeConfiguration<RecipeLike>
{
    public void Configure(EntityTypeBuilder<RecipeLike> b)
    {
        b.ToTable("RecipeLikes");
        b.HasKey(x => new { x.RecipeId, x.UserId });
        b.HasOne(x => x.Recipe).WithMany(x => x.Likes).HasForeignKey(x => x.RecipeId);
        b.HasOne(x => x.User).WithMany(x => x.Likes).HasForeignKey(x => x.UserId);
    }
}
