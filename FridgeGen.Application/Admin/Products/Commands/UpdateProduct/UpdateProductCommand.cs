using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Products.Commands.UpdateProduct;

public record UpdateProductCommand(Guid Id, string Name, string? Icon, string? CategoryId, string AdminId) : IRequest<Result>;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Result>
{
    public Task<Result> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success());
    }
}
