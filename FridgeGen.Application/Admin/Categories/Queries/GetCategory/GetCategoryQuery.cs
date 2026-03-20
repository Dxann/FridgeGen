using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Categories.Queries.GetCategory;

public record GetCategoryQuery(Guid Id) : IRequest<Result<object>>;

public class GetCategoryQueryHandler : IRequestHandler<GetCategoryQuery, Result<object>>
{
    public Task<Result<object>> Handle(GetCategoryQuery request, CancellationToken cancellationToken)
    {
        var category = new { Id = request.Id };
        return Task.FromResult(Result<object>.Success(category));
    }
}
