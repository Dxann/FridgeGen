using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Notifications.Commands.MarkAsRead;

public record MarkAsReadCommand(Guid NotificationId, string AdminId) : IRequest<Result>;

public class MarkAsReadCommandHandler : IRequestHandler<MarkAsReadCommand, Result>
{
    public Task<Result> Handle(MarkAsReadCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success());
    }
}
