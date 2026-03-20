using MediatR;

namespace FridgeGen.Application.Auth.Commands.Login;

public record LoginCommand(string EmailOrUserName, string Password) : IRequest<LoginResult>;

public record LoginResult(bool Success, Guid? UserId, string? UserName, string? Token, string? Error);
