using FridgeGen.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FridgeGen.Infrastructure.Data.Configurations;

public class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> b)
    {
        b.ToTable("Recipes");
        b.HasKey(x => x.Id);
        b.HasOne(x => x.Author).WithMany(x => x.Recipes).HasForeignKey(x => x.AuthorId);
        b.HasOne(x => x.Category).WithMany(x => x.Recipes).HasForeignKey(x => x.CategoryId);
        b.HasIndex(x => x.Status);
        b.HasIndex(x => new { x.Status, x.CreatedAt });
    }
}
