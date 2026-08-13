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

    public class IRDTransactionRegisterReportController : Controller
    {
        private readonly ILogger<IRDTransactionRegisterReportController> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IIRDTransactionRegisterReportService _IRDTransactionRegisterReportService;
        private readonly MVCDropdownHelper _mVCDropdownHelper;

        public IRDTransactionRegisterReportController(ILogger<IRDTransactionRegisterReportController> logger, IHttpContextAccessor contextAccessor, IIRDTransactionRegisterReportService IRDTransactionRegisterReportService, MVCDropdownHelper mVCDropdownHelper)
        {
            _logger = logger;
            _contextAccessor = contextAccessor;
            _IRDTransactionRegisterReportService = IRDTransactionRegisterReportService;
            _mVCDropdownHelper = mVCDropdownHelper;
        }


        [Permission(Permissions.Reports.IrdReport)]
        [Route("Ird-Transaction-Register_Report")]
        public async Task<IActionResult> IRDTransactionRegisterReport(
    int branchId,
         DateTime? fromDate,
        DateTime? toDate,
        string? fiscalYear,
        string? UserId)
        {
            var model = new IRDTransactionRegisterFilter
            {
                BranchId = branchId,
                FromDate = fromDate ?? DateTime.Today,
                ToDate = toDate ?? DateTime.Today,
                FiscalYear = fiscalYear,
                UserId = UserId
            };


            var fromDateValue = model.FromDate.Date;

            if (fromDateValue < model.ToDate.AddMonths(-1))
            {
                model.FromDate = model.FromDate;
                model.ToDate = model.ToDate;
                ViewBag.ErrorMessage = "Date range cannot be older than one month.";
                return View(model);
            }


            model.Reports = await _IRDTransactionRegisterReportService.GetIRDTransactionRegisterReportAsync(
                model.BranchId,
                model.FromDate,
                model.ToDate,
                model.FiscalYear,
                model.UserId
                );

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
