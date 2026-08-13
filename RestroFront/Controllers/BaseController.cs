using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RestroFront.Helpers;
using RestroFront.Models;
using System.Diagnostics;

namespace RestroFront.Controllers
{

    public abstract class BaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var token =
                CookieHelper.GetAccessToken(HttpContext.Request);

            if (string.IsNullOrWhiteSpace(token))
            {
                context.Result =
                    RedirectToAction("Login", "Auth");
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}
