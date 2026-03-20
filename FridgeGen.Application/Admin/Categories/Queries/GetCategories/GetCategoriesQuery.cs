using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Categories.Queries.GetCategories;

public record GetCategoriesQuery : IRequest<Result<object>>;

public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, Result<object>>
{
    public Task<Result<object>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = new object[] { };
        return Task.FromResult(Result<object>.Success(categories));
    }
}
