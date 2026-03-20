namespace FridgeGen.Application.DTOs;

public record BannerDto
{
    public Guid Id { get; init; }
    public string ImageUrl { get; init; } = string.Empty;
    public string RedirectUrl { get; init; } = string.Empty;
    public int DisplayOrder { get; init; }
}
