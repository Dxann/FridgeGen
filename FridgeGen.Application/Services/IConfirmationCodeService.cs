namespace FridgeGen.Application.Services;

public interface IConfirmationCodeService
{
    Task<string> GenerateAndSendCodeAsync(string email, ConfirmationCodeType type);
    Task<bool> ValidateCodeAsync(string email, string code, ConfirmationCodeType type);
    Task<bool> CanSendCodeAsync(string email);
    Task RecordAttemptAsync(string email);
}

public enum ConfirmationCodeType
{
    Registration,
    PasswordReset,
    EmailChange
}
