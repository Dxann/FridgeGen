using System;

namespace FridgeGen.Domain.Entities;

public class RecipeComment
{
    public Guid Id { get; set; }
    public Guid RecipeId { get; set; }
    public Guid UserId { get; set; }
    public Guid? ParentCommentId { get; set; }

    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
    public Recipe Recipe { get; set; } = null!;
    public RecipeComment? ParentComment { get; set; }
}
