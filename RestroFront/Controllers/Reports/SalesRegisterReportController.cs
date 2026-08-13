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

    public class SalesRegisterReportController : Controller
    {
        private readonly ILogger<SalesRegisterReportController> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ISalesRegisterReportService _SalesRegisterReportService;
        private readonly MVCDropdownHelper _mVCDropdownHelper;

        public SalesRegisterReportController(ILogger<SalesRegisterReportController> logger, IHttpContextAccessor contextAccessor, ISalesRegisterReportService SalesRegisterReportService, MVCDropdownHelper mVCDropdownHelper)
        {
            _logger = logger;
            _contextAccessor = contextAccessor;
            _SalesRegisterReportService = SalesRegisterReportService;
            _mVCDropdownHelper = mVCDropdownHelper;
        }

        [Permission(Permissions.Reports.SalesRegister)]
        [Route("Sales-Register-Report")]
        public async Task<IActionResult> SalesRegisterReport(
     DateTime? fromDate,
     DateTime? toDate,
     int branchId,
     int? outletId,
     string? UserId)
        {
            var model = new SalesRegisterReportViewModel
            {
                FromDate = fromDate ?? DateTime.Today,
                ToDate = toDate ?? DateTime.Today,
                BranchId = branchId,
                OutletId = outletId,
                UserId = UserId
            };


            var fromDateValue = model.FromDate.Date;

            if (fromDateValue < DateTime.Today.AddMonths(-1))
            {
                return View(model);
            }


            model.Reports = await _SalesRegisterReportService.GetSalesRegisterReportAsync(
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
