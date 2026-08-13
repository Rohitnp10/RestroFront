using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Reporting.NETCore;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Helpers;
using RestaurantManagementSystem.Web.Services.Implementations;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;
using RestroFront.Models;
using System.Diagnostics;

namespace RestroFront.Controllers
{
    [Authorize]

    public class SalesReportController : Controller
    {
        private readonly ILogger<SalesReportController> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ISalesReportService _salesReportService;
        private readonly MVCDropdownHelper _mVCDropdownHelper;

        public SalesReportController(ILogger<SalesReportController> logger, IHttpContextAccessor contextAccessor, ISalesReportService salesReportService, MVCDropdownHelper mVCDropdownHelper)
        {
            _logger = logger;
            _contextAccessor = contextAccessor;
            _salesReportService = salesReportService;
            _mVCDropdownHelper = mVCDropdownHelper;
        }

        [Permission(Permissions.Reports.SalesReport)]
        [Route("Sales-Report")]
        public async Task<IActionResult> SalesReport(
     DateTime? fromDate,
     DateTime? toDate,
     int? orderStatus,
     string? billingStatus)
        {
            var model = new SalesReportViewModel
            {
                FromDate = fromDate ?? DateTime.Today,
                ToDate = toDate ?? DateTime.Today,
                OrderStatus = orderStatus,
                BillingStatus = billingStatus ?? "ALL"
            };

            var fromDateValue = model.FromDate.Date;

            if (fromDateValue < DateTime.Today.AddMonths(-1))
            {
                return View(model);
            }

            model.Reports = await _salesReportService.GetSalesReportAsync(
                model.FromDate,
                model.ToDate,
                model.OrderStatus,
                model.BillingStatus);

            ViewBag.Members = await _mVCDropdownHelper.GetStaffDropdownAsync(null, true); //Staff List


            return View(model);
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
