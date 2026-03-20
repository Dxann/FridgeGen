using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Products.Commands.CreateProduct;

public record CreateProductCommand(string Name, string? Icon, string? CategoryId, string AdminId) : IRequest<Result>;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result>
{
    public Task<Result> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success());
    }
}
