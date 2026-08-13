using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Web.Helpers;
using RestaurantManagementSystem.Web.Services.Implementations;
using RestroFront.Models;
using System.Diagnostics;

namespace RestroFront.Controllers
{

    public class LicenseController : Controller
    {
        private readonly IHttpContextAccessor _httpContext;
        private readonly ISystemMenuService _systemMenuService;

        public LicenseController(IHttpContextAccessor httpContext, ISystemMenuService systemMenuService)
        {
            _httpContext = httpContext;
            _systemMenuService = systemMenuService;
        }

        [AllowAnonymous] // Optional, if this page should be accessible without authentication
        public IActionResult LicenseExpired()
        {
            ViewBag.Error = TempData["Error"]?.ToString();
            return View();
        }

     
    }
}
