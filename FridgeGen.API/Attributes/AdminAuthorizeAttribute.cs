using FridgeGen.Domain.Entities;
using FridgeGen.API.Middleware;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FridgeGen.API.Attributes;

public class AdminAuthorizeAttribute : Attribute, IAuthorizationFilter
{
    private readonly AdminPermission? _requiredPermission;

    public AdminAuthorizeAttribute()
    {
    }

    public AdminAuthorizeAttribute(AdminPermission requiredPermission) : this()
    {
        _requiredPermission = requiredPermission;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        // Skip authorization if [AllowAnonymous] is present
        if (context.ActionDescriptor.EndpointMetadata.Any(em => em is AllowAnonymousAttribute))
        {
            return;
        }

        var adminId = context.HttpContext.GetAdminId();
        if (!adminId.HasValue)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        if (_requiredPermission.HasValue)
        {
            if (!context.HttpContext.HasAdminPermission(_requiredPermission.Value))
            {
                context.Result = new ForbidResult();
                return;
            }
        }
    }
}

public class RequireAdminPermissionAttribute : AdminAuthorizeAttribute
{
    public RequireAdminPermissionAttribute(AdminPermission permission) : base(permission)
    {
    }
}
