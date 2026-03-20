using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Recipes.Commands.RejectRecipe;

public record RejectRecipeCommand(Guid RecipeId, string Reason, string AdminId) : IRequest<Result>;

public class RejectRecipeCommandHandler : IRequestHandler<RejectRecipeCommand, Result>
{
    public Task<Result> Handle(RejectRecipeCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success());
    }
}
