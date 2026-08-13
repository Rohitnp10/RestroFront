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

    public class SalesDetailReportController : Controller
    {
        private readonly ILogger<SalesDetailReportController> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ISalesDetailReportService _SalesDetailReportService;
        private readonly MVCDropdownHelper _mVCDropdownHelper;

        public SalesDetailReportController(ILogger<SalesDetailReportController> logger, IHttpContextAccessor contextAccessor, ISalesDetailReportService SalesDetailReportService, MVCDropdownHelper mVCDropdownHelper)
        {
            _logger = logger;
            _contextAccessor = contextAccessor;
            _SalesDetailReportService = SalesDetailReportService;
            _mVCDropdownHelper = mVCDropdownHelper;
        }

        [Permission(Permissions.Reports.SalesDetail)]
        [Route("Sales-Detail-Report")]
        public async Task<IActionResult> SalesDetailReport(
  DateTime? fromDate,
        DateTime? toDate,
        int branchId,
        int? outletId,
        string? orderType,
        int? menuId,
        string? UserId)
        {
            var model = new SalesDetailReportViewModel
            {
                FromDate = fromDate ?? DateTime.Today,
                ToDate = toDate ?? DateTime.Today,
                BranchId = branchId,
                OutletId = outletId,
                OrderType = orderType,
                MenuId = menuId,
                UserId = UserId
            };


            var fromDateValue = model.FromDate.Date;

            if (fromDateValue < DateTime.Today.AddMonths(-1))
            {
                return View(model);
            }


            model.Reports = await _SalesDetailReportService.GetSalesDetailReportAsync(
                model.FromDate,
                model.ToDate,
                model.BranchId,
                model.OutletId,
                model.OrderType,
                model.MenuId,
                model.UserId
                );
            ViewBag.Menus = await _mVCDropdownHelper.GetMenuDropdownAsync(null, true); //Menu List
            ViewBag.Outlets = await _mVCDropdownHelper.GetOutletDropdownAsync(null, true); //Outlets List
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
