using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Products.Commands.DeleteProduct;

public record DeleteProductCommand(Guid Id, string AdminId) : IRequest<Result>;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Result>
{
    public Task<Result> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success());
    }
}
