using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FridgeGen.Application.Common;
using FridgeGen.Domain.Entities;

namespace FridgeGen.Application.Admin.Auth.Commands.Login;

public record AdminLoginCommand(string Login, string Password) : IRequest<Result<AdminLoginResult>>;

public record AdminLoginResult(string AdminId, string Token, string Login, int Permissions);

public class AdminLoginCommandHandler : IRequestHandler<AdminLoginCommand, Result<AdminLoginResult>>
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<AdminLoginCommandHandler> _logger;

    public AdminLoginCommandHandler(IConfiguration configuration, ILogger<AdminLoginCommandHandler> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public Task<Result<AdminLoginResult>> Handle(AdminLoginCommand request, CancellationToken cancellationToken)
    {
        // TODO: Implement actual login logic with database
        // For now, check hardcoded credentials
        if (request.Login == "Dxan" && request.Password == "MySiteAdmin9#@!")
        {
            var adminId = Guid.NewGuid().ToString();
            var token = GenerateJwtToken(adminId, request.Login, 15); // All permissions = 15
            
            _logger.LogInformation("Admin {Login} logged in successfully", request.Login);

            return Task.FromResult(Result<AdminLoginResult>.Success(new AdminLoginResult(adminId, token, request.Login, 15)));
        }

        return Task.FromResult(Result<AdminLoginResult>.Failure("Invalid credentials"));
    }

    private string GenerateJwtToken(string adminId, string login, int permissions)
    {
        var jwtSecret = _configuration["Jwt:SecretKey"] ?? _configuration["JWT_SECRET"] ?? "FridgeGen-SuperSecretKey-ChangeInProduction-Min32Chars";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
        
        var claims = new[]
        {
            new Claim("admin_id", adminId),
            new Claim("admin_login", login),
            new Claim("admin_permissions", permissions.ToString()),
            new Claim(JwtRegisteredClaimNames.Sub, adminId),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddDays(7), // Token expires in 7 days
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature),
            Issuer = "FridgeGen",
            Audience = "FridgeGen"
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        
        return tokenHandler.WriteToken(token);
    }
}
