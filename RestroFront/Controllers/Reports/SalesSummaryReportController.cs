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

    public class SalesSummaryReportController : Controller
    {
        private readonly ILogger<SalesSummaryReportController> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ISalesSummaryReportService _SalesSummaryReportService;
        private readonly IBillInfoService _BillInfoService;
        private readonly IBillDetailPrintService _billService;
        private readonly MVCDropdownHelper _mVCDropdownHelper;


        public SalesSummaryReportController(ILogger<SalesSummaryReportController> logger, IHttpContextAccessor contextAccessor, ISalesSummaryReportService SalesSummaryReportService, IBillInfoService billInfoService, IBillDetailPrintService billService, MVCDropdownHelper mVCDropdownHelper)
        {
            _logger = logger;
            _contextAccessor = contextAccessor;
            _SalesSummaryReportService = SalesSummaryReportService;
            _BillInfoService = billInfoService;
            _billService = billService;
            _mVCDropdownHelper = mVCDropdownHelper;
        }

        [Permission(Permissions.Reports.SalesSummary)]
        [Route("Sales-Summary-Report")]
        public async Task<IActionResult> SalesSummaryReport(
             DateTime? fromDate,
        DateTime? toDate,
        int branchId,
        int? outletId,
        string? orderType = null,
        string? UserId = null)
        {
            var model = new SalesSummaryReportViewModel
            {
                FromDate = fromDate ?? DateTime.Today,
                ToDate = toDate ?? DateTime.Today,
                BranchId = branchId,
                Outletid = outletId,
                OrderType = orderType,
                UserId = UserId

            };


            var fromDateValue = model.FromDate.Date;

            if (fromDateValue < DateTime.Today.AddMonths(-1))
            {
                return View(model);
            }


            model.Reports = await _SalesSummaryReportService.GetSalesSummaryReportAsync(
                model.FromDate,
                model.ToDate,
                model.BranchId,
                model.Outletid,
                model.OrderType,
                model.UserId);

            ViewBag.Outlets = await _mVCDropdownHelper.GetOutletDropdownAsync(null, true); //Outlet List
            ViewBag.Members = await _mVCDropdownHelper.GetStaffDropdownAsync(null, true); //Staff List

            return View(model);
        }



        public async Task<IActionResult> Print(int BillId)
        {
            try
            {
                BillId = 69;
                var billPrintDetails =
                    await _billService.GetBillDetailsByIdAsync(BillId);

                if (billPrintDetails == null)
                {
                    return NotFound("Bill not found.");
                }

                LocalReport report = new LocalReport();

                string reportPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "Reports",
                    "SalesSummary.rdlc");

                report.ReportPath = reportPath;

               // Header Dataset
                var headerData = new List<BillDetailsPrintDto>
        {
            billPrintDetails
        };

                // Detail Dataset
                var detailData =
                    billPrintDetails.Items ??
                    new List<BillItemPrintDetailsDto>();

                Console.WriteLine(billPrintDetails.GetType().Name);
                Console.WriteLine(billPrintDetails.Items.Count);

                report.DataSources.Add(
                    new ReportDataSource(
                        "SalesSummary",
                        detailData));

                report.DataSources.Add(
                    new ReportDataSource(
                        "BillItemPrintDetails",
                        detailData));

                byte[] pdf = report.Render("PDF");

                //return File(
                //    pdf,
                //    "application/pdf",
                //    $"Invoice_{billPrintDetails.BillNo}.pdf");
                return File(
           pdf,
           "application/pdf");
            }
            catch (Exception ex)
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
