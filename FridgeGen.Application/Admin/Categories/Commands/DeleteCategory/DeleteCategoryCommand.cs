using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Categories.Commands.DeleteCategory;

public record DeleteCategoryCommand(Guid Id, string AdminId) : IRequest<Result>;

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, Result>
{
    public Task<Result> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success());
    }
}
