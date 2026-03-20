using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Products.Queries.GetProduct;

public record GetProductQuery(Guid Id) : IRequest<Result<object>>;

public class GetProductQueryHandler : IRequestHandler<GetProductQuery, Result<object>>
{
    public Task<Result<object>> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        var product = new { Id = request.Id };
        return Task.FromResult(Result<object>.Success(product));
    }
}
