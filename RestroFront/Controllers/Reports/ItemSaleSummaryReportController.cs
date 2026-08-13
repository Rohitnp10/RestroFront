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

    public class ItemSaleSummaryReportController : Controller
    {
        private readonly ILogger<ItemSaleSummaryReportController> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IItemSaleSummaryReportService _ItemSaleSummaryReportService;
        private readonly MVCDropdownHelper _mVCDropdownHelper;

        public ItemSaleSummaryReportController(ILogger<ItemSaleSummaryReportController> logger, IHttpContextAccessor contextAccessor, IItemSaleSummaryReportService ItemSaleSummaryReportService, MVCDropdownHelper mVCDropdownHelper)
        {
            _logger = logger;
            _contextAccessor = contextAccessor;
            _ItemSaleSummaryReportService = ItemSaleSummaryReportService;
            _mVCDropdownHelper = mVCDropdownHelper;
        }

        [Permission(Permissions.Reports.ItemSales)]
        [Route("Item-Sales-Summary-Report")]
        public async Task<IActionResult> ItemSaleSummaryReport(
      DateTime? fromDate,
        DateTime? toDate,
        int branchId,
        int? menuHeaderId,
        int? outletId,
        string? UserId)
        {
            var model = new ItemSaleSummaryReportViewModel
            {
                FromDate = fromDate ?? DateTime.Today,
                ToDate = toDate ?? DateTime.Today,
                BranchId = branchId,
                MenuHeaderId = menuHeaderId,
                OutletId = outletId,
                UserId = UserId
            };

            var fromDateValue = model.FromDate.Date;

            if (fromDateValue < DateTime.Today.AddMonths(-1))
            {
                return View(model);
            }

            model.Reports = await _ItemSaleSummaryReportService.GetItemSaleSummaryReportAsync(
                model.FromDate,
                model.ToDate,
                model.BranchId,
                model.MenuHeaderId,
                model.OutletId,
                model.UserId);

            ViewBag.MenuHeaders = await _mVCDropdownHelper.GetMenuHeaderDropdownAsync(null, true); //Staff List
            ViewBag.Outlets = await _mVCDropdownHelper.GetOutletDropdownAsync(null, true); //Staff List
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
