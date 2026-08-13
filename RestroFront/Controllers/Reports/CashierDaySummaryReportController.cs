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

    public class CashierDaySummaryReportController : Controller
    {
        private readonly ILogger<CashierDaySummaryReportController> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ICashierDaySummaryReportService _CashierDaySummaryReportService;
        private readonly MVCDropdownHelper _mVCDropdownHelper;

        public CashierDaySummaryReportController(ILogger<CashierDaySummaryReportController> logger, IHttpContextAccessor contextAccessor, ICashierDaySummaryReportService CashierDaySummaryReportService, MVCDropdownHelper mVCDropdownHelper)
        {
            _logger = logger;
            _contextAccessor = contextAccessor;
            _CashierDaySummaryReportService = CashierDaySummaryReportService;
            _mVCDropdownHelper = mVCDropdownHelper;
        }

        [Permission(Permissions.Reports.Cashier)]
        [Route("Cashier-Sales-Summary")]
        public async Task<IActionResult> CashierDaySummaryReport(
      DateTime? fromDate,
     int BranchId,
     int? OutletId)
        {
            var effectiveDate = fromDate ?? DateTime.Today;
            var model = new CashierDaySummaryReportFilter
            {
                ReportDate = effectiveDate,
                BranchId = BranchId > 0 ? BranchId : 1,
                OutletId = OutletId,
            };

            model.CashierDaySummaryReport = await _CashierDaySummaryReportService.GetCashierDaySummaryReportAsync(
                model.ReportDate,
                model.BranchId,
                model.OutletId);
            ViewBag.Outlets = await _mVCDropdownHelper.GetOutletDropdownAsync(null, true); //Staff List
            ViewBag.Members = await _mVCDropdownHelper.GetStaffDropdownAsync(null, true); //Staff List


            return View("CashierDaySummaryReport",model);
        }

        //public IActionResult CashierDaySummary()
        //{
        //    CashierDaySummaryVm model = new();
        //    return View("CashierDaySummary", model);
        //}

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
