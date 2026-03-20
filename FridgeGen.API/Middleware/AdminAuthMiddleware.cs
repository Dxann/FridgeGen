using FridgeGen.Domain.Entities;
using FridgeGen.Infrastructure.Data;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Logging;

namespace FridgeGen.API.Middleware;

public class AdminAuthMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AdminAuthMiddleware> _logger;

    public AdminAuthMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<AdminAuthMiddleware> logger)
    {
        _next = next;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, AppDbContext dbContext)
    {
        var token = GetTokenFromRequest(context);
        
        if (!string.IsNullOrEmpty(token))
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var jwtSecret = _configuration["Jwt:SecretKey"] ?? _configuration["JWT_SECRET"] ?? "FridgeGen-SuperSecretKey-ChangeInProduction-Min32Chars";
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
                
                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = key,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                };

                var principal = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);
                
                var adminIdClaim = principal.FindFirst("admin_id");
                var loginClaim = principal.FindFirst("admin_login");
                var permissionsClaim = principal.FindFirst("admin_permissions");
                
                if (adminIdClaim != null && loginClaim != null && permissionsClaim != null)
                {
                    var adminId = Guid.Parse(adminIdClaim.Value);

                    // NOTE: At the moment AdminLogin issues tokens with a generated admin_id.
                    // Until AdminUsers are properly persisted/seeded, we trust the token claims here.
                    context.Items["AdminId"] = adminId;
                    context.Items["AdminLogin"] = loginClaim.Value;
                    context.Items["AdminPermissions"] = Enum.Parse<AdminPermission>(permissionsClaim.Value);
                }
                else
                {
                    _logger.LogWarning(
                        "Admin token validated but required claims are missing. Has admin_id={HasAdminId}, admin_login={HasLogin}, admin_permissions={HasPerm}. Path={Path}",
                        adminIdClaim != null,
                        loginClaim != null,
                        permissionsClaim != null,
                        context.Request.Path);
                }
            }
            catch (Exception ex)
            {
                // Token validation failed, continue without admin context
                _logger.LogWarning(ex, "Admin token validation failed. Path={Path}", context.Request.Path);
            }
        }
        else
        {
            // No token for an /api/admin request - will likely become 401 later.
            _logger.LogDebug("No admin token found in request. Path={Path}", context.Request.Path);
        }

        await _next(context);
    }

    private static string? GetTokenFromRequest(HttpContext context)
    {
        return context.Request.Query["access_token"].FirstOrDefault()
            ?? context.Request.Headers.Authorization.FirstOrDefault()?.Replace("Bearer ", "");
    }
}

public static class AdminAuthExtensions
{
    public static Guid? GetAdminId(this HttpContext context)
    {
        return context.Items.TryGetValue("AdminId", out var adminId) && adminId is Guid id ? id : null;
    }

    public static string? GetAdminLogin(this HttpContext context)
    {
        return context.Items.TryGetValue("AdminLogin", out var login) && login is string l ? l : null;
    }

    public static AdminPermission? GetAdminPermissions(this HttpContext context)
    {
        return context.Items.TryGetValue("AdminPermissions", out var permissions) && permissions is AdminPermission p ? p : null;
    }

    public static bool HasAdminPermission(this HttpContext context, AdminPermission requiredPermission)
    {
        var permissions = context.GetAdminPermissions();
        return permissions.HasValue && (permissions.Value & requiredPermission) == requiredPermission;
    }

    public static IApplicationBuilder UseAdminAuth(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<AdminAuthMiddleware>();
    }
}
