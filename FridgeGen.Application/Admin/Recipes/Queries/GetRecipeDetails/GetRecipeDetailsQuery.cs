using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Recipes.Queries.GetRecipeDetails;

public record GetRecipeDetailsQuery(Guid Id) : IRequest<Result<object>>;

public class GetRecipeDetailsQueryHandler : IRequestHandler<GetRecipeDetailsQuery, Result<object>>
{
    public Task<Result<object>> Handle(GetRecipeDetailsQuery request, CancellationToken cancellationToken)
    {
        var recipe = new { Id = request.Id };
        return Task.FromResult(Result<object>.Success(recipe));
    }
}
