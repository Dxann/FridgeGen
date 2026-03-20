using MediatR;

namespace FridgeGen.Application.Auth.Commands.ResetPassword;

public record ResetPasswordCommand(string Email, string NewPassword) : IRequest<Result>;

public class Result
{
    public bool Success { get; init; }
    public string? Error { get; init; }

    public static Result SuccessResult() => new() { Success = true };
    public static Result FailureResult(string error) => new() { Success = false, Error = error };
}
