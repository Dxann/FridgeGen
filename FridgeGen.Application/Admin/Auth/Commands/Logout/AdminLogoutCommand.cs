using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Auth.Commands.Logout;

public record AdminLogoutCommand(string AdminId) : IRequest<Result>;

public class AdminLogoutCommandHandler : IRequestHandler<AdminLogoutCommand, Result>
{
    public Task<Result> Handle(AdminLogoutCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success());
    }
}
