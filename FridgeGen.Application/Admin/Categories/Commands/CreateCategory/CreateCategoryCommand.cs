using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Categories.Commands.CreateCategory;

public record CreateCategoryCommand(string Name, string? Description, string? Color, string? Icon, int SortOrder, bool IsSpecial, string AdminId) : IRequest<Result>;

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Result>
{
    public Task<Result> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success());
    }
}
