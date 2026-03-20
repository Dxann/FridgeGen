using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Products.Queries.GetProducts;

public record GetProductsQuery(int Page, int PageSize, string? Search, string? CategoryId) : IRequest<Result<object>>;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, Result<object>>
{
    public Task<Result<object>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var products = new object[] { };
        return Task.FromResult(Result<object>.Success(products));
    }
}
