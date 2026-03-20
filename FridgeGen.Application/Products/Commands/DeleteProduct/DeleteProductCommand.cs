using MediatR;

namespace FridgeGen.Application.Products.Commands.DeleteProduct;

public record DeleteProductCommand : IRequest<DeleteProductResult>
{
    public Guid Id { get; init; }
}

public record DeleteProductResult(bool Success, string? Error);
