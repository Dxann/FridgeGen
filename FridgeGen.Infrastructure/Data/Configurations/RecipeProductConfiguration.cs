using FridgeGen.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FridgeGen.Infrastructure.Data.Configurations;

public class RecipeProductConfiguration : IEntityTypeConfiguration<RecipeProduct>
{
    public void Configure(EntityTypeBuilder<RecipeProduct> b)
    {
        b.ToTable("RecipeProducts");
        b.HasKey(x => new { x.RecipeId, x.ProductId });
        b.HasOne(x => x.Recipe).WithMany(x => x.RecipeProducts).HasForeignKey(x => x.RecipeId);
        b.HasOne(x => x.Product).WithMany(x => x.RecipeProducts).HasForeignKey(x => x.ProductId);
    }
}
