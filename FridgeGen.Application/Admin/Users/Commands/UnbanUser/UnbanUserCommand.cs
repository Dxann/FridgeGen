using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Users.Commands.UnbanUser;

public record UnbanUserCommand(Guid UserId, string AdminId) : IRequest<Result>;

public class UnbanUserCommandHandler : IRequestHandler<UnbanUserCommand, Result>
{
    public Task<Result> Handle(UnbanUserCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success());
    }
}
