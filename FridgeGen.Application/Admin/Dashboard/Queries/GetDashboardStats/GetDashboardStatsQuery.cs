using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Dashboard.Queries.GetDashboardStats;

public record GetDashboardStatsQuery : IRequest<Result<object>>;

public class GetDashboardStatsQueryHandler : IRequestHandler<GetDashboardStatsQuery, Result<object>>
{
    public Task<Result<object>> Handle(GetDashboardStatsQuery request, CancellationToken cancellationToken)
    {
        var stats = new { TotalUsers = 100, TotalRecipes = 50 };
        return Task.FromResult(Result<object>.Success(stats));
    }
}
