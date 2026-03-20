using System;

namespace FridgeGen.Domain.Entities;

public class RecipeCommentLike
{
    public Guid CommentId { get; set; }
    public Guid UserId { get; set; }
    public DateTime CreatedAt { get; set; }

    public RecipeComment Comment { get; set; } = null!;
    public User User { get; set; } = null!;
}
