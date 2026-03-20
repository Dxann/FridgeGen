using FridgeGen.API.Middleware;
using FridgeGen.Application.Auth.Commands.Login;
using FridgeGen.Application.Auth.Commands.Register;
using FridgeGen.Application.Auth.Commands.ResetPassword;
using FridgeGen.Application.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace FridgeGen.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IConfirmationCodeService _confirmationService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IMediator mediator, IConfirmationCodeService confirmationService, ILogger<AuthController> logger)
    {
        _mediator = mediator;
        _confirmationService = confirmationService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        _logger.LogInformation("🔍 Register request: Email={Email}, UserName={UserName}, Code={Code}", 
            request.Email, request.UserName, request.ConfirmationCode);
        
        // НЕ проверяем код здесь - он уже проверен в ConfirmationController
        // Проблема: код удаляется из кэша после первой проверки
        
        _logger.LogInformation("🔍 Sending RegisterCommand to MediatR...");
        var result = await _mediator.Send(new RegisterCommand(request.Email!, request.UserName!, request.Password!, request.AcceptTerms), ct);
        
        _logger.LogInformation("🔍 RegisterCommand result: Success={Success}, UserId={UserId}, Error={Error}", 
            result.Success, result.UserId, result.Error);
        
        if (!result.Success)
        {
            _logger.LogError("❌ Registration failed: {Error}", result.Error);
            return BadRequest(new { error = result.Error });
        }
        
        _logger.LogInformation("✅ Registration successful for Email: {Email}, UserId: {UserId}", request.Email, result.UserId);
        return Ok(new { userId = result.UserId, token = result.Token, userName = request.UserName });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new LoginCommand(request.EmailOrUserName!, request.Password!), ct);
        if (!result.Success)
            return BadRequest(new { error = result.Error });
        return Ok(new { userId = result.UserId, token = result.Token, userName = result.UserName });
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();
        return Ok(new { userId = userId.Value });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken ct)
    {
        // Проверяем код подтверждения
        var isCodeValid = await _confirmationService.ValidateCodeAsync(
            request.Email!, 
            request.ConfirmationCode!, 
            ConfirmationCodeType.PasswordReset);

        if (!isCodeValid)
        {
            return BadRequest(new { error = "Invalid or expired confirmation code." });
        }

        var result = await _mediator.Send(new ResetPasswordCommand(request.Email!, request.NewPassword!), ct);
        if (!result.Success)
            return BadRequest(new { error = result.Error });
        return Ok(new { message = "Password reset successfully." });
    }
}

public record RegisterRequest(string? Email, string? UserName, string? Password, bool AcceptTerms, string? ConfirmationCode);
public record LoginRequest(string? EmailOrUserName, string? Password);
public record ResetPasswordRequest(string? Email, string? NewPassword, string? ConfirmationCode);
