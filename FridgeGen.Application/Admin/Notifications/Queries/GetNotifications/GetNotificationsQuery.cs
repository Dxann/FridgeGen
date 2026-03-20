using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Notifications.Queries.GetNotifications;

public record GetNotificationsQuery(int Page, int PageSize, bool? IsRead, string? Search) : IRequest<Result<object>>;

public class GetNotificationsQueryHandler : IRequestHandler<GetNotificationsQuery, Result<object>>
{
    public Task<Result<object>> Handle(GetNotificationsQuery request, CancellationToken cancellationToken)
    {
        var notifications = new object[] { };
        return Task.FromResult(Result<object>.Success(notifications));
    }
}
