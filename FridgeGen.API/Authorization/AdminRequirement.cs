using Microsoft.AspNetCore.Authorization;
using FridgeGen.API.Middleware;

namespace FridgeGen.API.Authorization;

public class AdminRequirement : IAuthorizationRequirement
{
}

public class AdminRequirementHandler : AuthorizationHandler<AdminRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, AdminRequirement requirement)
    {
        if (context.Resource is HttpContext httpContext)
        {
            var adminId = httpContext.GetAdminId();
            if (adminId.HasValue)
            {
                context.Succeed(requirement);
            }
        }
        
        return Task.CompletedTask;
    }
}
