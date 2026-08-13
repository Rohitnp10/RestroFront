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

    public class DateConversionController : Controller
    {
        private readonly ILogger<DateConversionController> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IDateConversionService _DateConversionService;
        public DateConversionController(ILogger<DateConversionController> logger, IHttpContextAccessor contextAccessor, IDateConversionService DateConversionService)
        {
            _logger = logger;
            _contextAccessor = contextAccessor;
            _DateConversionService = DateConversionService;
        }

        [Route("Date-Conversion")]
        public async Task<IActionResult> DateConversion(
  DateTime adDate)
        {
            DateConversionDto dateConversion = new();
            dateConversion = await _DateConversionService.GetDateConversionAsync( adDate );
            return View(dateConversion);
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
