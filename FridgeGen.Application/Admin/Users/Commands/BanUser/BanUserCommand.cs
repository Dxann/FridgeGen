using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Users.Commands.BanUser;

public record BanUserCommand(Guid UserId, string Reason, bool Permanent) : IRequest<Result>;

public class BanUserCommandHandler : IRequestHandler<BanUserCommand, Result>
{
    public Task<Result> Handle(BanUserCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success());
    }
}
