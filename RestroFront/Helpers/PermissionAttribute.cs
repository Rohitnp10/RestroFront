using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace RestroFront.Helpers;

public class PermissionAttribute : Attribute, IAuthorizationFilter
{
    private readonly string _permission;
    public PermissionAttribute(string permission) => _permission = permission;

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;

        if (user.Identity?.IsAuthenticated != true)
        {
            context.Result = new ChallengeResult();
            return;
        }

        // SuperAdmin & Admin bypass everything
        if (user.IsInRole("SuperAdmin") || user.IsInRole("Admin"))
        {
            return;
        }


        bool hasPermission = user.Claims.Any(c => c.Type == "permission" && c.Value == _permission);

        if (!hasPermission)
        {
            context.Result = new ForbidResult();
        }
    }
}
