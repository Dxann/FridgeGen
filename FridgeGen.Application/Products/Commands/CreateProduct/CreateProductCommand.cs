using MediatR;

namespace FridgeGen.Application.Products.Commands.CreateProduct;

public record CreateProductCommand : IRequest<CreateProductResult>
{
    public string Name { get; init; } = string.Empty;
    public string Unit { get; init; } = string.Empty;
    public string? IconUrl { get; init; }
    public Guid? ProductCategoryId { get; init; }
}

public record CreateProductResult(bool Success, Guid? ProductId, string? Error);
