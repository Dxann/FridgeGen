using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Categories.Commands.UpdateCategory;

public record UpdateCategoryCommand(Guid Id, string Name, string? Description, string? Color, string? Icon, int SortOrder, bool IsSpecial, string AdminId) : IRequest<Result>;

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, Result>
{
    public Task<Result> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success());
    }
}
