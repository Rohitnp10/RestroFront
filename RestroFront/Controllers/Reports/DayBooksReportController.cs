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

    public class DayBooksReportController : Controller
    {
        private readonly ILogger<DayBooksReportController> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IDayBooksReportService _DayBooksReportService;
        private readonly IPdfService _pdfService;
        private readonly IRazorViewToStringRenderer _viewRenderer;
        private readonly MVCDropdownHelper _mVCDropdownHelper;

        public DayBooksReportController(ILogger<DayBooksReportController> logger, IHttpContextAccessor contextAccessor, IDayBooksReportService DayBooksReportService, IPdfService pdfService, IRazorViewToStringRenderer viewRenderer, MVCDropdownHelper mVCDropdownHelper)
        {
            _logger = logger;
            _contextAccessor = contextAccessor;
            _DayBooksReportService = DayBooksReportService;
            _pdfService = pdfService;
            _viewRenderer = viewRenderer;
            _mVCDropdownHelper = mVCDropdownHelper;
        }

        [Permission(Permissions.Reports.DayBook)]
        [Route("Day-Book-Report")]
        public async Task<IActionResult> DayBooksReport(
      DateTime? fromDate,
     int BranchId,
     string? UserId)
        {
            DayBookReportDto dayBooksReport = new DayBookReportDto();
            var effectiveDate = fromDate ?? DateTime.Today;
            var model = new DayBooksReportFilter
            {
                ReportDate = effectiveDate,
                BranchId = BranchId > 0 ? BranchId : 1
            };

            model.DayBooksReport = await _DayBooksReportService.GetDayBooksReportAsync(
                effectiveDate,
                BranchId
                );
            ViewBag.Members = await _mVCDropdownHelper.GetStaffDropdownAsync(null, true); //Staff List
            return View(model);
        }

        [Route("GetDayBookReport")]
        public async Task<IActionResult> GetDayBookReport(
   DateTime? ReportDate,
  int BranchId)
        {
            DayBookReportDto dayBooksReport = new DayBookReportDto();
            var effectiveDate = ReportDate ?? DateTime.Today;
            var model = new DayBooksReportFilter
            {
                ReportDate = effectiveDate,
                BranchId = BranchId > 0 ? BranchId : 1
            };

            model.DayBooksReport = await _DayBooksReportService.GetDayBooksReportAsync(
                effectiveDate,
                BranchId
                );

            return Json(new { success = true, data = model.DayBooksReport });
        }


        /// <summary>
        /// Builds the shared print DTO from your existing service call.
        /// Reused by both PrintHtml and PrintPdf so there's one source of truth.
        /// </summary>
        private async Task<DayBookPrintDto> BuildPrintModelAsync(DateTime reportDate, int branchId)
        {
            var report = await _DayBooksReportService.GetDayBooksReportAsync(reportDate, branchId);

            // Adjust property names below to match your actual DayBookReportDto shape
            // (Summary + Details), based on the sp_GetDayBookReport result sets.
            return new DayBookPrintDto
            {
                ReportDate = reportDate,
                //NepaliDate = report.Summary.NepaliDate ?? "",     // if you expose it; else remove
                //BranchName = report.Summary.BranchName ?? $"Branch {branchId}",
                OpeningBalance = report.Summary.OpeningBalance,
                TotalCashIn = report.Summary.TotalCashIn,
                TotalCashOut = report.Summary.TotalCashOut,
                TotalCreditPay = report.Summary.TotalCreditPay,
                ClosingBalance = report.Summary.ClosingBalance,
                Details = report.Transactions.Select(d => new DayBookDetailDto
                {
                    TxnDate = d.TxnDate,
                    Particulars = d.Particulars,
                    RefNo = d.RefNo,
                    CashIn = d.CashIn,
                    CashOut = d.CashOut,
                    CreditPay = d.CreditPay
                }).ToList()
            };
        }

        /// <summary>
        /// Opens a clean, standalone HTML page (no site layout/nav) with a Print
        /// button. The browser's native print dialog handles the rest - no server
        /// side PDF work involved at all.
        /// </summary>
        [Route("Day-Book-Report/Print-Html")]
        public async Task<IActionResult> PrintHtml(DateTime? ReportDate, int BranchId)
        {
            var effectiveDate = ReportDate ?? DateTime.Today;
            var model = await BuildPrintModelAsync(effectiveDate, BranchId > 0 ? BranchId : 1);

            // Renders Views/DayBooksReport/_PrintDayBook.cshtml (Layout = null in the view itself)
            return View("_PrintDayBook", model);
        }

        /// <summary>
        /// Renders the SAME view to a string, feeds it to DinkToPdf, and returns
        /// the resulting PDF bytes as a downloadable file.
        /// </summary>
        [Route("Day-Book-Report/Print-Pdf")]
        public async Task<IActionResult> PrintPdf(DateTime? ReportDate, int BranchId)
        {
            var effectiveDate = ReportDate ?? DateTime.Today;

            var model = await BuildPrintModelAsync(
                effectiveDate,
                BranchId > 0 ? BranchId : 1);

            var html = await _viewRenderer.RenderViewToStringAsync(
                "/Views/DayBooksReport/_PrintDayBookPdf.cshtml",
                model);

            var pdfBytes = _pdfService.ConvertHtmlToPdf(
                html,
                $"Day Book Report {effectiveDate:yyyy-MM-dd}");

            Response.Headers.Append(
                "Content-Disposition",
                $"inline; filename=DayBookReport_{effectiveDate:yyyyMMdd}.pdf");

            return File(pdfBytes, "application/pdf");
        }


    }
}
