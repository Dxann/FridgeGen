namespace FridgeGen.Domain.Entities;

public enum NotificationType
{
    RecipePublished = 0,
    RecipeRejected = 1,
    NewFollower = 2,
    RecipeLiked = 3,
    RecipeDeletedByAdmin = 4,
    UserBanned = 5,
    RecipeCommented = 6
}

public class Notification
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public NotificationType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Message { get; set; }
    public Guid? RelatedRecipeId { get; set; }
    public Guid? RelatedUserId { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}
