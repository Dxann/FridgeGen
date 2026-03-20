using FridgeGen.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FridgeGen.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConfirmationController : ControllerBase
{
    private readonly IConfirmationCodeService _confirmationService;
    private readonly ILogger<ConfirmationController> _logger;

    public ConfirmationController(
        IConfirmationCodeService confirmationService,
        ILogger<ConfirmationController> logger)
    {
        _confirmationService = confirmationService;
        _logger = logger;
    }

    [HttpPost("send-registration-code")]
    public async Task<IActionResult> SendRegistrationCode([FromBody] SendCodeRequest request)
    {
        try
        {
            if (!await _confirmationService.CanSendCodeAsync(request.Email))
            {
                return BadRequest(new { error = "Too many attempts. Please try again later." });
            }

            await _confirmationService.GenerateAndSendCodeAsync(request.Email, ConfirmationCodeType.Registration);
            return Ok(new { message = "Confirmation code sent successfully." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send registration code to {Email}", request.Email);
            return StatusCode(500, new { error = "Failed to send confirmation code." });
        }
    }

    [HttpPost("verify-registration-code")]
    public async Task<IActionResult> VerifyRegistrationCode([FromBody] VerifyCodeRequest request)
    {
        try
        {
            var isValid = await _confirmationService.ValidateCodeAsync(
                request.Email, 
                request.Code, 
                ConfirmationCodeType.Registration);

            if (!isValid)
            {
                return BadRequest(new { error = "Invalid or expired confirmation code." });
            }

            return Ok(new { message = "Code verified successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to verify registration code for {Email}", request.Email);
            return StatusCode(500, new { error = "Failed to verify confirmation code." });
        }
    }

    [HttpPost("send-password-reset-code")]
    public async Task<IActionResult> SendPasswordResetCode([FromBody] SendCodeRequest request)
    {
        try
        {
            if (!await _confirmationService.CanSendCodeAsync(request.Email))
            {
                return BadRequest(new { error = "Too many attempts. Please try again later." });
            }

            await _confirmationService.GenerateAndSendCodeAsync(request.Email, ConfirmationCodeType.PasswordReset);
            return Ok(new { message = "Password reset code sent successfully." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send password reset code to {Email}", request.Email);
            return StatusCode(500, new { error = "Failed to send password reset code." });
        }
    }

    [HttpPost("verify-password-reset-code")]
    public async Task<IActionResult> VerifyPasswordResetCode([FromBody] VerifyCodeRequest request)
    {
        try
        {
            var isValid = await _confirmationService.ValidateCodeAsync(
                request.Email, 
                request.Code, 
                ConfirmationCodeType.PasswordReset);

            if (!isValid)
            {
                return BadRequest(new { error = "Invalid or expired confirmation code." });
            }

            return Ok(new { message = "Code verified successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to verify password reset code for {Email}", request.Email);
            return StatusCode(500, new { error = "Failed to verify confirmation code." });
        }
    }

    [HttpPost("send-email-change-code")]
    public async Task<IActionResult> SendEmailChangeCode([FromBody] SendCodeRequest request)
    {
        try
        {
            if (!await _confirmationService.CanSendCodeAsync(request.Email))
            {
                return BadRequest(new { error = "Too many attempts. Please try again later." });
            }

            await _confirmationService.GenerateAndSendCodeAsync(request.Email, ConfirmationCodeType.EmailChange);
            return Ok(new { message = "Email change code sent successfully." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email change code to {Email}", request.Email);
            return StatusCode(500, new { error = "Failed to send confirmation code." });
        }
    }

    [HttpPost("verify-email-change-code")]
    public async Task<IActionResult> VerifyEmailChangeCode([FromBody] VerifyCodeRequest request)
    {
        try
        {
            var isValid = await _confirmationService.ValidateCodeAsync(
                request.Email, 
                request.Code, 
                ConfirmationCodeType.EmailChange);

            if (!isValid)
            {
                return BadRequest(new { error = "Invalid or expired confirmation code." });
            }

            return Ok(new { message = "Code verified successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to verify email change code for {Email}", request.Email);
            return StatusCode(500, new { error = "Failed to verify confirmation code." });
        }
    }
}

public class SendCodeRequest
{
    public string Email { get; set; } = string.Empty;
}

public class VerifyCodeRequest
{
    public string Email { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}
