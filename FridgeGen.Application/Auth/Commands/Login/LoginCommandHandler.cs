using FridgeGen.Application.Common.Interfaces;
using MediatR;

namespace FridgeGen.Application.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResult>
{
    private readonly IIdentityService _identity;
    private readonly IJwtService _jwt;

    public LoginCommandHandler(IIdentityService identity, IJwtService jwt)
    {
        _identity = identity;
        _jwt = jwt;
    }

    public async Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var (success, userId, error) = await _identity.LoginAsync(request.EmailOrUserName, request.Password, cancellationToken);
        if (!success || !userId.HasValue)
            return new LoginResult(false, null, null, null, error ?? "Login failed");

        var user = await _identity.GetUserByIdAsync(userId.Value, cancellationToken);
        var token = _jwt.GenerateToken(userId.Value, user?.UserName ?? "");
        return new LoginResult(true, userId, user?.UserName, token, null);
    }
}
