using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Reporting.NETCore;
using RestaurantManagementSystem.Web.Helpers;
using RestaurantManagementSystem.Web.Services.Implementations;
using RestroFront.Interfaces.Setup;
using RestroFront.Models;
using System.Diagnostics;

namespace RestroFront.Controllers
{
    [Authorize]

    public class MenuPdfController : Controller
    {
        private readonly ILogger<MenuPdfController> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IMenuPdfService _MenuPdfService;
        public MenuPdfController(ILogger<MenuPdfController> logger, IHttpContextAccessor contextAccessor, IMenuPdfService MenuPdfService)
        {
            _logger = logger;
            _contextAccessor = contextAccessor;
            _MenuPdfService = MenuPdfService;
        }

        [Route("Menu-Report")]
        public async Task<IActionResult> MenuPdf()
        {
            try
            {
                var model = await _MenuPdfService.GetMenuPdfAsync();
                return View(model);
            }
            catch (Exception)
            {

                throw;
            }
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
