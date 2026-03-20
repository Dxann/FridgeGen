using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Banners.Queries.GetBanner;

public record GetBannerQuery(Guid Id) : IRequest<Result<object>>;

public class GetBannerQueryHandler : IRequestHandler<GetBannerQuery, Result<object>>
{
    public Task<Result<object>> Handle(GetBannerQuery request, CancellationToken cancellationToken)
    {
        var banner = new { Id = request.Id };
        return Task.FromResult(Result<object>.Success(banner));
    }
}
