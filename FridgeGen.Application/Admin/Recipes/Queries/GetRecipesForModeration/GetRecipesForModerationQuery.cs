using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Recipes.Queries.GetRecipesForModeration;

public record GetRecipesForModerationQuery(int Page, int PageSize, string? Status, string? Search, string? CategoryId) : IRequest<Result<object>>;

public class GetRecipesForModerationQueryHandler : IRequestHandler<GetRecipesForModerationQuery, Result<object>>
{
    public Task<Result<object>> Handle(GetRecipesForModerationQuery request, CancellationToken cancellationToken)
    {
        var recipes = new object[] { };
        return Task.FromResult(Result<object>.Success(recipes));
    }
}
