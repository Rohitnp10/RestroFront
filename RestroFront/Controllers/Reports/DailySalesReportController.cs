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

    public class DailySalesReportController : Controller
    {
        private readonly ILogger<DailySalesReportController> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IDailySalesReportService _DailySalesReportService;
        private readonly MVCDropdownHelper _mVCDropdownHelper;
        public DailySalesReportController(ILogger<DailySalesReportController> logger, IHttpContextAccessor contextAccessor, IDailySalesReportService DailySalesReportService, MVCDropdownHelper mVCDropdownHelper)
        {
            _logger = logger;
            _contextAccessor = contextAccessor;
            _DailySalesReportService = DailySalesReportService;
            _mVCDropdownHelper = mVCDropdownHelper;
        }

        [Permission(Permissions.Reports.DailySales)]
        [Route("Daily-Sales-Report")]
        public async Task<IActionResult> DailySalesReport(
      DateTime? fromDate,
     int BranchId,
     int? OutletId,
     string? StaffId)
        {
            var effectiveDate = fromDate ?? DateTime.Today;
            var model = new DailySalesReportFilter
            {
                ReportDate = effectiveDate,
                BranchId = BranchId > 0 ? BranchId : 1,
                OutletId = OutletId,
                StaffId = StaffId
            };

            model.DailySalesReport = await _DailySalesReportService.GetDailySalesReportAsync(
                model.ReportDate,
                model.BranchId,
                model.OutletId,
                model.StaffId);
            ViewBag.Outlets = await _mVCDropdownHelper.GetOutletDropdownAsync(null,true); //Staff List
            ViewBag.Members = await _mVCDropdownHelper.GetStaffDropdownAsync(null,true); //Staff List
            return View(model);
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
