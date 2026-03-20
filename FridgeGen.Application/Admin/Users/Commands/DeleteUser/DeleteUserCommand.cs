using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Users.Commands.DeleteUser;

public record DeleteUserCommand(Guid UserId, string AdminId) : IRequest<Result>;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Result>
{
    public Task<Result> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success());
    }
}
