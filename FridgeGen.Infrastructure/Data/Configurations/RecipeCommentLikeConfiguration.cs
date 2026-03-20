using FridgeGen.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FridgeGen.Infrastructure.Data.Configurations;

public class RecipeCommentLikeConfiguration : IEntityTypeConfiguration<RecipeCommentLike>
{
    public void Configure(EntityTypeBuilder<RecipeCommentLike> builder)
    {
        builder.ToTable("RecipeCommentLikes");
        builder.HasKey(x => new { x.CommentId, x.UserId });

        builder.HasIndex(x => new { x.CommentId, x.CreatedAt });

        builder.HasOne(x => x.Comment)
            .WithMany()
            .HasForeignKey(x => x.CommentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
