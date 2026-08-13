using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Application.DTOs.Reports_Dto.Bank;
using RestaurantManagementSystem.Web.Common;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;      // adjust to wherever IBankReportService lives
using RestroFront.Models;

namespace RestroFront.Controllers
{
    [Authorize]
    public class BankReportController : Controller
    {
        private readonly ILogger<BankReportController> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IBankReportService _bankReportService;   // adjust interface name if different
        private readonly IPdfService _pdfService;
        private readonly IRazorViewToStringRenderer _viewRenderer;
        private readonly MVCDropdownHelper _mVCDropdownHelper;

        public BankReportController(
            ILogger<BankReportController> logger,
            IHttpContextAccessor contextAccessor,
            IBankReportService bankReportService,
            IPdfService pdfService,
            IRazorViewToStringRenderer viewRenderer,
            MVCDropdownHelper mVCDropdownHelper)
        {
            _logger = logger;
            _contextAccessor = contextAccessor;
            _bankReportService = bankReportService;
            _pdfService = pdfService;
            _viewRenderer = viewRenderer;
            _mVCDropdownHelper = mVCDropdownHelper;
        }

        [Permission(Permissions.Reports.Bank)]
        [Route("Bank-Report")]
        public async Task<IActionResult> BankReport(DateTime? ReportDate, int BranchId)
        {
            var effectiveDate = ReportDate ?? DateTime.Today;
            var model = new BankReportReportFilter
            {
                ReportDate = effectiveDate,
                BranchId = BranchId > 0 ? BranchId : 1
            };

            model.BankReport = await _bankReportService.GetBankReportAsync(effectiveDate, model.BranchId);
            ViewBag.Members = await _mVCDropdownHelper.GetStaffDropdownAsync(null, true); //Staff List

            return View(model);
        }

        [Permission(Permissions.Reports.Bank)]
        [Route("GetBankReport")]
        public async Task<IActionResult> GetBankReport(DateTime? ReportDate, int BranchId)
        {
            var effectiveDate = ReportDate ?? DateTime.Today;
            var branchId = BranchId > 0 ? BranchId : 1;

            var data = await _bankReportService.GetBankReportAsync(effectiveDate, branchId);

            return Json(new { success = true, data });
        }

        /// <summary>
        /// Builds the shared print DTO. Reused by both PrintHtml and PrintPdf.
        /// </summary>
        private async Task<BankReportPrintDto> BuildPrintModelAsync(DateTime reportDate, int branchId)
        {
            var report = await _bankReportService.GetBankReportAsync(reportDate, branchId);

            return new BankReportPrintDto
            {
                ReportDate = reportDate,
                BranchName = $"Branch {branchId}",   // swap in real branch name lookup if you have one
                Summary = report.Summary,
                Transactions = report.Transactions
            };
        }

        /// <summary>
        /// Standalone HTML page (no site layout/nav) with a Print button -
        /// browser's native print dialog handles the rest.
        /// </summary>
        [Route("Bank-Report/Print-Html")]
        public async Task<IActionResult> PrintHtml(DateTime? ReportDate, int BranchId)
        {
            var effectiveDate = ReportDate ?? DateTime.Today;
            var model = await BuildPrintModelAsync(effectiveDate, BranchId > 0 ? BranchId : 1);

            // Renders Views/BankReport/_PrintBankReport.cshtml (Layout = null in the view)
            return View("_PrintBankReport", model);
        }

        /// <summary>
        /// Renders the PDF-specific view to a string, feeds it to DinkToPdf,
        /// and returns the resulting bytes inline as a PDF.
        /// </summary>
        [Route("Bank-Report/Print-Pdf")]
        public async Task<IActionResult> PrintPdf(DateTime? ReportDate, int BranchId)
        {
            var effectiveDate = ReportDate ?? DateTime.Today;
            var model = await BuildPrintModelAsync(effectiveDate, BranchId > 0 ? BranchId : 1);

            var html = await _viewRenderer.RenderViewToStringAsync(
                "/Views/BankReport/_PrintBankReportPdf.cshtml",
                model);

            var pdfBytes = _pdfService.ConvertHtmlToPdf(
                html,
                $"Bank Report {effectiveDate:yyyy-MM-dd}");

            Response.Headers.Append(
                "Content-Disposition",
                $"inline; filename=BankReport_{effectiveDate:yyyyMMdd}.pdf");

            return File(pdfBytes, "application/pdf");
        }
    }
}
