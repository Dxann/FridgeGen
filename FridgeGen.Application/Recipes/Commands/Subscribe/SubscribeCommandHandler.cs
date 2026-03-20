using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Application.Recipes.Commands.Subscribe;

public class SubscribeCommandHandler : IRequestHandler<SubscribeCommand, Unit>
{
    private readonly IAppDbContext _db;

    public SubscribeCommandHandler(IAppDbContext db) => _db = db;

    private static async Task TrimNotificationsAsync(IAppDbContext db, Guid userId, int keepLast, CancellationToken ct)
    {
        var oldIds = await db.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Skip(keepLast)
            .Select(n => n.Id)
            .ToListAsync(ct);

        if (oldIds.Count == 0) return;

        db.Notifications.RemoveRange(db.Notifications.Where(n => oldIds.Contains(n.Id)));
        await db.SaveChangesAsync(ct);
    }

    public async Task<Unit> Handle(SubscribeCommand request, CancellationToken cancellationToken)
    {
        if (request.SubscriberId == request.FollowingId) return Unit.Value;
        var exists = await _db.Subscriptions.AnyAsync(s => s.SubscriberId == request.SubscriberId && s.FollowingId == request.FollowingId, cancellationToken);
        if (exists)
            _db.Subscriptions.RemoveRange(_db.Subscriptions.Where(s => s.SubscriberId == request.SubscriberId && s.FollowingId == request.FollowingId));
        else
        {
            _db.Subscriptions.Add(new Subscription { SubscriberId = request.SubscriberId, FollowingId = request.FollowingId, SubscribedAt = DateTime.UtcNow });

            var subscriberName = await _db.Users
                .Where(u => u.Id == request.SubscriberId)
                .Select(u => u.DisplayName ?? u.UserName)
                .FirstOrDefaultAsync(cancellationToken);

            _db.Notifications.Add(new Notification
            {
                Id = Guid.NewGuid(),
                UserId = request.FollowingId,
                Type = NotificationType.NewFollower,
                Title = "Новый подписчик",
                Message = string.IsNullOrWhiteSpace(subscriberName)
                    ? "На вас подписались"
                    : $"На вас подписался(ась) {subscriberName}",
                RelatedUserId = request.SubscriberId,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });
        }
        await _db.SaveChangesAsync(cancellationToken);

        await TrimNotificationsAsync(_db, request.FollowingId, 15, cancellationToken);
        return Unit.Value;
    }
}
