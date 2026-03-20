using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Application.Notifications.Queries.GetNotifications;

public class GetNotificationsQueryHandler : IRequestHandler<GetNotificationsQuery, GetNotificationsResponse>
{
    private readonly IAppDbContext _db;

    public GetNotificationsQueryHandler(IAppDbContext db) => _db = db;

    public async Task<GetNotificationsResponse> Handle(GetNotificationsQuery request, CancellationToken cancellationToken)
    {
        var query = _db.Notifications.AsNoTracking().Where(n => n.UserId == request.UserId).OrderByDescending(n => n.CreatedAt);
        var totalCount = await query.CountAsync(cancellationToken);
        var list = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(n => new NotificationDto
            {
                Id = n.Id,
                Type = n.Type,
                Title = n.Title,
                Message = n.Message,
                RelatedRecipeId = n.RelatedRecipeId,
                RelatedUserId = n.RelatedUserId,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync(cancellationToken);
        return new GetNotificationsResponse(list, totalCount);
    }
}
