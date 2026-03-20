using FridgeGen.Domain.Entities;

namespace FridgeGen.Application.DTOs;

public record NotificationDto
{
    public Guid Id { get; init; }
    public NotificationType Type { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Message { get; init; }
    public Guid? RelatedRecipeId { get; init; }
    public Guid? RelatedUserId { get; init; }
    public bool IsRead { get; init; }
    public DateTime CreatedAt { get; init; }
}
