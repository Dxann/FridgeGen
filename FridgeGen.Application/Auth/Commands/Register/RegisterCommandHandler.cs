using FridgeGen.Application.Common.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FridgeGen.Application.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, RegisterResult>
{
    private readonly IIdentityService _identity;
    private readonly IJwtService _jwt;
    private readonly ILogger<RegisterCommandHandler> _logger;

    public RegisterCommandHandler(IIdentityService identity, IJwtService jwt, ILogger<RegisterCommandHandler> logger)
    {
        _identity = identity;
        _jwt = jwt;
        _logger = logger;
    }

    public async Task<RegisterResult> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("🔍 Starting registration for Email: {Email}, UserName: {UserName}", request.Email, request.UserName);
        
        if (!request.AcceptTerms)
        {
            _logger.LogWarning("❌ Registration failed: Terms not accepted");
            return new RegisterResult(false, null, null, "Необходимо принять условия Пользовательского соглашения");
        }

        _logger.LogInformation("🔍 Calling IdentityService.RegisterAsync...");
        var (success, userId, error) = await _identity.RegisterAsync(request.Email, request.UserName, request.Password, cancellationToken);
        
        _logger.LogInformation("🔍 IdentityService result: Success={Success}, UserId={UserId}, Error={Error}", success, userId, error);
        
        if (!success || !userId.HasValue)
        {
            _logger.LogError("❌ Registration failed: {Error}", error ?? "Ошибка регистрации");
            return new RegisterResult(false, null, null, error ?? "Ошибка регистрации");
        }

        _logger.LogInformation("🔍 Generating JWT token for UserId: {UserId}", userId.Value);
        var token = _jwt.GenerateToken(userId.Value, request.UserName);
        
        _logger.LogInformation("✅ Registration successful for Email: {Email}, UserId: {UserId}", request.Email, userId.Value);
        return new RegisterResult(true, userId, token, null);
    }
}
