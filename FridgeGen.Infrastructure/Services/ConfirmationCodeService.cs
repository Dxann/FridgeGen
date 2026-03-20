using FridgeGen.Application.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FridgeGen.Infrastructure.Services;

public class ConfirmationCodeService : IConfirmationCodeService
{
    private readonly IMemoryCache _cache;
    private readonly IEmailService _emailService;
    private readonly ConfirmationSettings _settings;
    private readonly ILogger<ConfirmationCodeService> _logger;

    public ConfirmationCodeService(
        IMemoryCache cache,
        IEmailService emailService,
        IOptions<ConfirmationSettings> settings,
        ILogger<ConfirmationCodeService> logger)
    {
        _cache = cache;
        _emailService = emailService;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<string> GenerateAndSendCodeAsync(string email, ConfirmationCodeType type)
    {
        if (!await CanSendCodeAsync(email))
        {
            throw new InvalidOperationException("Too many attempts. Please try again later.");
        }

        var code = GenerateCode();
        var cacheKey = GetCacheKey(email, type);
        
        // Сохраняем код в кэш на 5 минут
        _cache.Set(cacheKey, code, TimeSpan.FromMinutes(_settings.CodeExpiryMinutes));
        
        // Увеличиваем счетчик попыток
        await RecordAttemptAsync(email);

        // Отправляем email
        try
        {
            switch (type)
            {
                case ConfirmationCodeType.Registration:
                    await _emailService.SendConfirmationCodeAsync(email, code);
                    break;
                case ConfirmationCodeType.PasswordReset:
                    await _emailService.SendPasswordResetCodeAsync(email, code);
                    break;
                case ConfirmationCodeType.EmailChange:
                    await _emailService.SendEmailChangeCodeAsync(email, code);
                    break;
            }
            
            _logger.LogInformation("Confirmation code sent to {Email} for {Type}", email, type);
            return code;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send confirmation code to {Email}", email);
            // Удаляем код из кэша если отправка не удалась
            _cache.Remove(cacheKey);
            throw;
        }
    }

    public Task<bool> ValidateCodeAsync(string email, string code, ConfirmationCodeType type)
    {
        var cacheKey = GetCacheKey(email, type);
        
        if (_cache.TryGetValue(cacheKey, out string? storedCode))
        {
            var isValid = storedCode == code;
            if (isValid)
            {
                // Удаляем код после успешной проверки
                _cache.Remove(cacheKey);
                _logger.LogInformation("Confirmation code validated successfully for {Email}", email);
            }
            return Task.FromResult(isValid);
        }
        
        return Task.FromResult(false);
    }

    public Task<bool> CanSendCodeAsync(string email)
    {
        var attemptsKey = $"email_attempts_{email}";
        var hourlyKey = $"email_hourly_{DateTime.UtcNow:yyyyMMddHH}_{email}";
        
        var attempts = _cache.Get<int>(attemptsKey);
        var hourlyCount = _cache.Get<int>(hourlyKey);
        
        return Task.FromResult(
            attempts < _settings.MaxAttemptsPerEmail && 
            hourlyCount < _settings.MaxEmailsPerHour);
    }

    public Task RecordAttemptAsync(string email)
    {
        var attemptsKey = $"email_attempts_{email}";
        var hourlyKey = $"email_hourly_{DateTime.UtcNow:yyyyMMddHH}_{email}";
        
        // Увеличиваем счетчик попыток (сбрасывается через час)
        _cache.Set(attemptsKey, _cache.Get<int>(attemptsKey) + 1, TimeSpan.FromHours(1));
        
        // Увеличиваем почасовой счетчик (сбрасывается через час)
        _cache.Set(hourlyKey, _cache.Get<int>(hourlyKey) + 1, TimeSpan.FromHours(1));
        
        return Task.CompletedTask;
    }

    private static string GenerateCode()
    {
        var random = new Random();
        return random.Next(100000, 999999).ToString();
    }

    private static string GetCacheKey(string email, ConfirmationCodeType type)
    {
        return $"confirmation_code_{type}_{email}";
    }
}

public class ConfirmationSettings
{
    public int CodeExpiryMinutes { get; set; } = 5;
    public int MaxAttemptsPerEmail { get; set; } = 3;
    public int MaxEmailsPerHour { get; set; } = 5;
}
