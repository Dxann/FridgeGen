using MediatR;

namespace FridgeGen.Application.Products.Commands.UpdateProduct;

public record UpdateProductCommand : IRequest<UpdateProductResult>
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Unit { get; init; } = string.Empty;
    public string? IconUrl { get; init; }
    public Guid? ProductCategoryId { get; init; }
}

public record UpdateProductResult(bool Success, string? Error);
