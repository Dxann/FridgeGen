using FridgeGen.Application.DTOs;
using MediatR;

namespace FridgeGen.Application.Notifications.Queries.GetNotifications;

public record GetNotificationsQuery(Guid UserId, int Page, int PageSize) : IRequest<GetNotificationsResponse>;

public record GetNotificationsResponse(List<NotificationDto> Notifications, int TotalCount);
