using FridgeGen.Application.Services;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Text;

namespace FridgeGen.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly SmtpSettings _smtpSettings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<SmtpSettings> smtpSettings, ILogger<EmailService> logger)
    {
        _smtpSettings = smtpSettings.Value;
        _logger = logger;
    }

    public async Task SendConfirmationCodeAsync(string email, string code)
    {
        var subject = "Код подтверждения CookGen";
        var body = $@"<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Код подтверждения</title>
</head>
<body style='font-family: Arial, sans-serif; background-color: #f4f4f4; margin: 0; padding: 20px;'>
    <div style='max-width: 600px; margin: 0 auto; background-color: white; border-radius: 8px; padding: 30px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);'>
        <div style='text-align: center; margin-bottom: 30px;'>
            <h1 style='background: linear-gradient(135deg, #F54B64, #F78361); -webkit-background-clip: text; -webkit-text-fill-color: transparent; background-clip: text; margin: 0; font-size: 28px; font-weight: bold;'>CookGen</h1>
            <p style='color: #6b7280; margin: 5px 0 0 0; font-size: 16px;'>Умный каталог рецептов</p>
        </div>
        
        <div style='background: linear-gradient(135deg, #F54B64, #F78361); border-radius: 12px; padding: 30px; margin: 20px 0; text-align: center; color: white;'>
            <h2 style='color: white; margin: 0 0 15px 0; font-size: 20px; font-weight: 600;'>Код подтверждения</h2>
            <div style='font-size: 36px; font-weight: bold; color: white; letter-spacing: 8px; margin: 20px 0; text-shadow: 0 2px 4px rgba(0,0,0,0.3); background: rgba(255,255,255,0.1); border-radius: 8px; padding: 15px; display: inline-block;'>{code}</div>
            <p style='color: rgba(255,255,255,0.9); margin: 15px 0 0 0; font-size: 14px;'>Действителен 5 минут</p>
        </div>
        
        <div style='color: #6b7280; font-size: 14px; line-height: 1.6; text-align: center;'>
            <p style='margin: 15px 0;'>Введите этот код на сайте <strong style='background: linear-gradient(135deg, #F54B64, #F78361); -webkit-background-clip: text; -webkit-text-fill-color: transparent; background-clip: text;'>CookGen</strong> для завершения регистрации.</p>
            <div style='margin: 25px 0; padding: 20px; background-color: #f8f9fa; border-radius: 8px; border-left: 4px solid #F54B64;'>
                <p style='margin: 0; font-size: 13px;'><strong>Безопасность:</strong> Никогда не передавайте этот код третьим лицам.</p>
            </div>
            <p style='margin-top: 20px; padding-top: 20px; border-top: 1px solid #e5e7eb; font-size: 12px;'>
                <small>Если вы не запрашивали этот код, просто проигнорируйте это письмо.</small>
            </p>
        </div>
        
        <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #e5e7eb;'>
            <p style='color: #9ca3af; font-size: 12px; margin: 0;'>С уважением,<br>Команда CookGen</p>
        </div>
    </div>
</body>
</html>";

        await SendEmailAsync(email, subject, body);
    }

    public async Task SendPasswordResetCodeAsync(string email, string code)
    {
        var subject = "Сброс пароля CookGen";
        var body = $@"<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Сброс пароля</title>
</head>
<body style='font-family: Arial, sans-serif; background-color: #f4f4f4; margin: 0; padding: 20px;'>
    <div style='max-width: 600px; margin: 0 auto; background-color: white; border-radius: 8px; padding: 30px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);'>
        <div style='text-align: center; margin-bottom: 30px;'>
            <h1 style='background: linear-gradient(135deg, #F54B64, #F78361); -webkit-background-clip: text; -webkit-text-fill-color: transparent; background-clip: text; margin: 0; font-size: 28px; font-weight: bold;'>CookGen</h1>
            <p style='color: #6b7280; margin: 5px 0 0 0; font-size: 16px;'>Умный каталог рецептов</p>
        </div>
        
        <div style='background-color: #f8f9fa; border-radius: 12px; padding: 20px; margin: 20px 0; text-align: center; border-left: 4px solid #F54B64;'>
            <h3 style='color: #6b7280; margin: 0 0 10px 0; font-size: 16px; font-weight: 600;'>Запрос на сброс пароля</h3>
            <p style='color: #6b7280; margin: 0; font-size: 14px;'>Кто-то запросил сброс пароля для вашего аккаунта</p>
        </div>
        
        <div style='background: linear-gradient(135deg, #F54B64, #F78361); border-radius: 12px; padding: 30px; margin: 20px 0; text-align: center; color: white;'>
            <h2 style='color: white; margin: 0 0 15px 0; font-size: 20px; font-weight: 600;'>Код для сброса пароля</h2>
            <div style='font-size: 36px; font-weight: bold; color: white; letter-spacing: 8px; margin: 20px 0; text-shadow: 0 2px 4px rgba(0,0,0,0.3); background: rgba(255,255,255,0.1); border-radius: 8px; padding: 15px; display: inline-block;'>{code}</div>
            <p style='color: rgba(255,255,255,0.9); margin: 15px 0 0 0; font-size: 14px;'>Действителен 5 минут</p>
        </div>
        
        <div style='color: #6b7280; font-size: 14px; line-height: 1.6; text-align: center;'>
            <p style='margin: 15px 0;'>Введите этот код на сайте <strong style='background: linear-gradient(135deg, #F54B64, #F78361); -webkit-background-clip: text; -webkit-text-fill-color: transparent; background-clip: text;'>CookGen</strong> для установки нового пароля.</p>
            <div style='margin: 25px 0; padding: 20px; background-color: #f8f9fa; border-radius: 8px; border-left: 4px solid #F54B64;'>
                <p style='margin: 0; font-size: 13px; color: #6b7280;'><strong>Безопасность:</strong> Если вы не запрашивали сброс пароля, проигнорируйте это письмо.</p>
            </div>
            <p style='margin-top: 20px; padding-top: 20px; border-top: 1px solid #e5e7eb; font-size: 12px;'>
                <small>Если вы не запрашивали этот код, просто проигнорируйте это письмо.</small>
            </p>
        </div>
        
        <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #e5e7eb;'>
            <p style='color: #9ca3af; font-size: 12px; margin: 0;'>С уважением,<br>Команда CookGen</p>
        </div>
    </div>
</body>
</html>";

        await SendEmailAsync(email, subject, body);
    }

    public async Task SendEmailChangeCodeAsync(string email, string code)
    {
        var subject = "Изменение email CookGen";
        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Изменение email</title>
</head>
<body style='font-family: Arial, sans-serif; background-color: #f4f4f4; margin: 0; padding: 20px;'>
    <div style='max-width: 600px; margin: 0 auto; background-color: white; border-radius: 8px; padding: 30px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);'>
        <div style='text-align: center; margin-bottom: 30px;'>
            <h1 style='color: #2563eb; margin: 0; font-size: 28px;'>CookGen</h1>
            <p style='color: #6b7280; margin: 5px 0 0 0; font-size: 16px;'>Умный каталог рецептов</p>
        </div>
        
        <div style='background-color: #fef3c7; border-left: 4px solid #f59e0b; padding: 15px; margin: 20px 0;'>
            <h3 style='color: #92400e; margin: 0 0 5px 0; font-size: 16px;'>Запрос на изменение email</h3>
            <p style='color: #78350f; margin: 0; font-size: 14px;'>Запрошено изменение email для вашего аккаунта</p>
        </div>
        
        <div style='background-color: #f8f9fa; border-radius: 8px; padding: 20px; margin: 20px 0; text-align: center;'>
            <h2 style='color: #333; margin: 0 0 10px 0; font-size: 18px;'>Код подтверждения</h2>
            <div style='font-size: 32px; font-weight: bold; color: #f59e0b; letter-spacing: 5px; margin: 15px 0;'>{code}</div>
            <p style='color: #6b7280; margin: 10px 0 0 0; font-size: 14px;'>Действителен 5 минут</p>
        </div>
        
        <div style='color: #6b7280; font-size: 14px; line-height: 1.5;'>
            <p>Введите этот код на сайте CookGen для подтверждения нового email.</p>
            <p style='margin-top: 20px; padding-top: 20px; border-top: 1px solid #e5e7eb;'>
                <small>Если вы не запрашивали изменение email, немедленно обратитесь в поддержку.</small>
            </p>
        </div>
    </div>
</body>
</html>";

        await SendEmailAsync(email, subject, body);
    }

    private async Task SendEmailAsync(string to, string subject, string body)
    {
        try
        {
            // ВРЕМЕННО: debug режим, пока не исправлен пароль Yandex
            var code = ExtractCodeFromBody(body);
            _logger.LogInformation("📧 EMAIL DEBUG - To: {To}, Subject: {Subject}", to, subject);
            _logger.LogInformation("📧 EMAIL DEBUG - Code: {Code}", code);
            _logger.LogInformation("📧 EMAIL DEBUG - Full body length: {Length}", body.Length);
            
            // Ищем код в большом контексте
            if (code == "не найден")
            {
                _logger.LogInformation("📧 EMAIL DEBUG - Searching for 6-digit code in body...");
                var allNumbers = System.Text.RegularExpressions.Regex.Matches(body, @"\d{6}");
                foreach (var match in allNumbers)
                {
                    _logger.LogInformation("📧 EMAIL DEBUG - Found 6-digit number: {Number}", match);
                }
            }
            
            // РЕАЛЬНАЯ ОТПРАВКА EMAIL
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_smtpSettings.FromName, _smtpSettings.Username));
            message.To.Add(new MailboxAddress("", to));
            message.Subject = subject;
            
            // Устанавливаем правильные заголовки для HTML
            message.Headers.Add("MIME-Version", "1.0");
            
            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = body,
                TextBody = $"Код подтверждения CookGen: {code}\n\nВведите этот код на сайте для завершения регистрации.\n\nДействителен 5 минут."
            };
            
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();

            static SecureSocketOptions GetOptions(int port, bool enableSsl)
            {
                if (port == 465) return SecureSocketOptions.SslOnConnect;
                if (port == 587) return SecureSocketOptions.StartTls;
                return enableSsl ? SecureSocketOptions.StartTlsWhenAvailable : SecureSocketOptions.None;
            }

            async Task ConnectWithFallbackAsync(CancellationToken ct)
            {
                var primaryPort = _smtpSettings.Port;
                var fallbackPort = primaryPort == 587 ? 465 : 587;

                try
                {
                    await client.ConnectAsync(_smtpSettings.Host, primaryPort, GetOptions(primaryPort, _smtpSettings.EnableSsl), ct);
                }
                catch (System.Net.Sockets.SocketException)
                {
                    _logger.LogWarning("SMTP connect failed on port {Port}. Retrying on {FallbackPort}", primaryPort, fallbackPort);
                    try { if (client.IsConnected) await client.DisconnectAsync(true, ct); } catch { }
                    await client.ConnectAsync(_smtpSettings.Host, fallbackPort, GetOptions(fallbackPort, _smtpSettings.EnableSsl), ct);
                }
            }

            await ConnectWithFallbackAsync(CancellationToken.None);
            await client.AuthenticateAsync(_smtpSettings.Username, _smtpSettings.Password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
            
            _logger.LogInformation("✅ Email sent successfully to {Email}", to);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {Email}. Error: {Error}", to, ex.Message);
            throw;
        }
    }
    
    private string ExtractCodeFromBody(string body)
    {
        // Извлекаем 6-значный код из тела письма
        var match = System.Text.RegularExpressions.Regex.Match(body, @">(\d{6})<");
        if (match.Success)
        {
            return match.Groups[1].Value;
        }
        
        // Альтернативный поиск
        match = System.Text.RegularExpressions.Regex.Match(body, @"(\d{6})");
        return match.Success ? match.Value : "не найден";
    }
}

public class SmtpSettings
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; }
    public bool EnableSsl { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromName { get; set; } = string.Empty;
}
