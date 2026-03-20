using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Recipes.Commands.ApproveRecipe;

public record ApproveRecipeCommand(Guid RecipeId) : IRequest<Result>;

public class ApproveRecipeCommandHandler : IRequestHandler<ApproveRecipeCommand, Result>
{
    public Task<Result> Handle(ApproveRecipeCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success());
    }
}
