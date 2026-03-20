using MediatR;

namespace FridgeGen.Application.Auth.Commands.Register;

public record RegisterCommand(string Email, string UserName, string Password, bool AcceptTerms) : IRequest<RegisterResult>;

public record RegisterResult(bool Success, Guid? UserId, string? Token, string? Error);
