using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using System.Security.Claims;

namespace RestroFront.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static bool HasPermission(this ClaimsPrincipal user, string permission)
        => user.Claims.Any(c => c.Type == "permission" && c.Value == permission);
}


//@if(User.HasPermission(Permissions.Menu.Create))
//    {
//    < a > Create Menu </ a >
//}