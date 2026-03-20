using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Banners.Queries.GetBanners;

public record GetBannersQuery(int Page, int PageSize, bool? IsActive) : IRequest<Result<object>>;

public class GetBannersQueryHandler : IRequestHandler<GetBannersQuery, Result<object>>
{
    public Task<Result<object>> Handle(GetBannersQuery request, CancellationToken cancellationToken)
    {
        var banners = new object[] { };
        return Task.FromResult(Result<object>.Success(banners));
    }
}
