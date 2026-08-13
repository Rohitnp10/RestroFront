using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Web.Helpers;
using RestaurantManagementSystem.Web.Services.Implementations;
using RestroFront.Models;
using System.Diagnostics;

namespace RestroFront.Controllers
{

    [Authorize]
    public class AccountController : Controller
    {
        private readonly IHttpContextAccessor _httpContext;
        private readonly ISystemMenuService _systemMenuService;

        public AccountController(IHttpContextAccessor httpContext, ISystemMenuService systemMenuService)
        {
            _httpContext = httpContext;
            _systemMenuService = systemMenuService;
        }

        public async Task<IActionResult> Index()
        {

            return View();
        }

        public IActionResult AccessDenied(string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        public IActionResult NotFound404()
        {
            return View("NotFound404");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
