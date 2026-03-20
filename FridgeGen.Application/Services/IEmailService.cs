namespace FridgeGen.Application.Services;

public interface IEmailService
{
    Task SendConfirmationCodeAsync(string email, string code);
    Task SendPasswordResetCodeAsync(string email, string code);
    Task SendEmailChangeCodeAsync(string email, string code);
}
