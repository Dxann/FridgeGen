namespace FridgeGen.Application.DTOs;

public record ProductCategoryDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? IconUrl { get; init; }
    public int DisplayOrder { get; init; }
    public List<ProductDto> Products { get; init; } = new();
}

public record ProductDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Unit { get; init; } = string.Empty;
    public string? IconUrl { get; init; }
    public Guid? ProductCategoryId { get; init; }
    public int DisplayOrder { get; init; }
}
