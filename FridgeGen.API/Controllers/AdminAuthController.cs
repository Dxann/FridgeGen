using FridgeGen.API.Middleware;
using FridgeGen.Application.Admin.Auth.Commands.Login;
using FridgeGen.Application.Admin.Auth.Commands.Logout;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FridgeGen.API.Controllers;

[ApiController]
[Route("api/admin/auth")]
public class AdminAuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminAuthController(IMediator mediator) => _mediator = mediator;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] AdminLoginRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new AdminLoginCommand(request.Login!, request.Password!), ct);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });
        return Ok(new { 
            adminId = result.Value.AdminId, 
            token = result.Value.Token, 
            login = result.Value.Login,
            permissions = result.Value.Permissions
        });
    }

    [HttpPost("logout")]
    [Authorize(Policy = "Admin")]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        var adminId = HttpContext.GetAdminId();
        if (!adminId.HasValue) return Unauthorized();
        
        var result = await _mediator.Send(new AdminLogoutCommand(adminId.Value.ToString()), ct);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });
        return Ok(new { message = "Logout successful" });
    }
}

public record AdminLoginRequest(string? Login, string? Password);
