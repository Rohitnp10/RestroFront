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

    public class ItemCancellationReportController : Controller
    {
        private readonly ILogger<ItemCancellationReportController> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IItemCancellationReportService _ItemCancellationReportService;
        private readonly MVCDropdownHelper _mVCDropdownHelper;

        public ItemCancellationReportController(ILogger<ItemCancellationReportController> logger, IHttpContextAccessor contextAccessor, IItemCancellationReportService ItemCancellationReportService, MVCDropdownHelper mVCDropdownHelper)
        {
            _logger = logger;
            _contextAccessor = contextAccessor;
            _ItemCancellationReportService = ItemCancellationReportService;
            _mVCDropdownHelper = mVCDropdownHelper;
        }

        [Permission(Permissions.Reports.CancelledItems)]
        [Route("Items-Cancellation-Report")]
        public async Task<IActionResult> ItemCancellationReport(
     DateTime? fromDate,
     DateTime? toDate,
     int branchId,
     int? outletId,string? UserId)
        {
            var model = new ItemCancellationReportViewModel
            {
                FromDate = fromDate ?? DateTime.Today,
                ToDate = toDate ?? DateTime.Today,
                BranchId = branchId,
                OutletId = outletId,
                UserId = UserId
            };


            var fromDateValue = model.FromDate.Date;
            var toDateValue = model.ToDate.Date;

            if (fromDateValue > toDateValue)
            {
                return View(model);
            }


            if (fromDateValue < DateTime.Today.AddMonths(-1))
            {
                return View(model);
            }

            model.Reports = await _ItemCancellationReportService.GetItemCancellationReportAsync(
                model.FromDate,
                model.ToDate,
                model.BranchId,
                model.OutletId,
                model.UserId);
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
