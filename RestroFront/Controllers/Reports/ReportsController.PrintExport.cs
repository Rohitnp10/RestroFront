using Microsoft.AspNetCore.Mvc;
using RestroFront.Helpers;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;

namespace RestroFront.Controllers
{
    public partial class ReportsController : Controller
    {
        private readonly IRazorViewToStringRenderer _viewRenderer;
        private readonly IPdfService _pdfService;
        private readonly IExcelExportService _excelExportService;
        private readonly IBillInfoService _BillInfoService;
        private readonly ICashierDaySummaryReportService _CashierDaySummaryReportService;
        private readonly IDailySalesReportService _DailySalesReportService;
        private readonly IIRDTransactionRegisterReportService _IRDTransactionRegisterReportService;
        private readonly IItemCancellationReportService _ItemCancellationReportService;
        private readonly IItemSaleSummaryReportService _ItemSaleSummaryReportService;
        private readonly ISalesDetailReportService _SalesDetailReportService;
        private readonly ISalesRegisterReportService _SalesRegisterReportService;
        private readonly ISalesSummaryReportService _SalesSummaryReportService;

        public ReportsController(
            IRazorViewToStringRenderer viewRenderer,
            IPdfService pdfService,
            IExcelExportService excelExportService,
            IBillInfoService billInfoService,
            ICashierDaySummaryReportService cashierDaySummaryReportService,
            IDailySalesReportService dailySalesReportService,
            IIRDTransactionRegisterReportService iRDTransactionRegisterReportService,
            IItemCancellationReportService itemCancellationReportService,
            IItemSaleSummaryReportService itemSaleSummaryReportService,
            ISalesDetailReportService salesDetailReportService,
            ISalesRegisterReportService salesRegisterReportService,
            ISalesSummaryReportService salesSummaryReportService)
        {
            _viewRenderer = viewRenderer;
            _pdfService = pdfService;
            _excelExportService = excelExportService;
            _BillInfoService = billInfoService;
            _CashierDaySummaryReportService = cashierDaySummaryReportService;
            _DailySalesReportService = dailySalesReportService;
            _IRDTransactionRegisterReportService = iRDTransactionRegisterReportService;
            _ItemCancellationReportService = itemCancellationReportService;
            _ItemSaleSummaryReportService = itemSaleSummaryReportService;
            _SalesDetailReportService = salesDetailReportService;
            _SalesRegisterReportService = salesRegisterReportService;
            _SalesSummaryReportService = salesSummaryReportService;
        }

        // =================================================================
        // 1) BILL INFO REPORT  ->  Bill-Report
        // =================================================================
        private async Task<BillInfoViewModel> BuildBillInfoModelAsync(DateTime? fromDate, DateTime? toDate, int? billId,string? UserId)
        {
            if (billId == 0) billId = null;

            var model = new BillInfoViewModel
            {
                FromDate = fromDate ?? DateTime.Today,
                ToDate = toDate ?? DateTime.Today,
                BillId = billId
            };

            model.Bill = await _BillInfoService.GetBillInfoAsync(model.FromDate, model.ToDate, model.BillId,UserId);
            return model;
        }

        [Route("Bill-Report/Print-Pdf")]
        public async Task<IActionResult> BillInfoPrintPdf(DateTime? fromDate, DateTime? toDate, int? billId, string? UserId)
        {
            var model = await BuildBillInfoModelAsync(fromDate, toDate, billId,UserId);
            var html = await _viewRenderer.RenderViewToStringAsync("/Views/Reports/_PrintBillInfoPdf.cshtml", model);
            var pdfBytes = _pdfService.ConvertHtmlToPdf(html, $"Bill Report {model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
            return File(pdfBytes, "application/pdf", $"BillReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.pdf");
        }

        [Route("Bill-Report/Export-Excel")]
        public async Task<IActionResult> BillInfoExportExcel(DateTime? fromDate, DateTime? toDate, int? billId, string? UserId)
        {
            var model = await BuildBillInfoModelAsync(fromDate, toDate, billId, UserId);
            var bytes = _excelExportService.Export(
                model.Bill, "Bill Report",
                "Bill Report", $"{model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"BillReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.xlsx");
        }

        // =================================================================
        // 2) CASHIER DAY SUMMARY  ->  Cashier-Sales-Summary
        // =================================================================
        private async Task<CashierDaySummaryReportFilter> BuildCashierDaySummaryModelAsync(DateTime? reportDate, int branchId, int? outletId)
        {
            var model = new CashierDaySummaryReportFilter
            {
                ReportDate = reportDate ?? DateTime.Today,
                BranchId = branchId > 0 ? branchId : 1,
                OutletId = outletId
            };
            model.CashierDaySummaryReport = await _CashierDaySummaryReportService.GetCashierDaySummaryReportAsync(
                model.ReportDate, model.BranchId, model.OutletId);
            return model;
        }

        [Route("Cashier-Sales-Summary/Print-Pdf")]
        public async Task<IActionResult> CashierDaySummaryReportPrintPdf(DateTime? reportDate, int branchId, int? outletId)
        {
            var model = await BuildCashierDaySummaryModelAsync(reportDate, branchId, outletId);
            var html = await _viewRenderer.RenderViewToStringAsync("/Views/Reports/_PrintCashierDaySummaryPdf.cshtml", model);
            var pdfBytes = _pdfService.ConvertHtmlToPdf(html, $"Cashier Day Summary {model.ReportDate:yyyy-MM-dd}");
            return File(pdfBytes, "application/pdf", $"CashierDaySummary_{model.ReportDate:yyyyMMdd}.pdf");
        }

        // Cashier Day Summary is 3 unrelated tables, not one flat list -> multi-sheet export.
        // BillCalculations and Total are single objects (not naturally a list), so each is
        // wrapped in a 1-item array purely so the reflection-based column writer has rows to read.
        [Route("Cashier-Sales-Summary/Export-Excel")]
        public async Task<IActionResult> CashierDaySummaryReportExportExcel(DateTime? reportDate, int branchId, int? outletId)
        {
            var model = await BuildCashierDaySummaryModelAsync(reportDate, branchId, outletId);
            var report = model.CashierDaySummaryReport;

            var bytes = _excelExportService.ExportMultiSheet(
                "Cashier Day Summary", $"{model.ReportDate:yyyy-MM-dd}",
                ("Bill Calculations", new[] { report.BillCalculations }),
                ("Bills", report.Bills),
                ("Total", new[] { report.Total })
            );

            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"CashierDaySummary_{model.ReportDate:yyyyMMdd}.xlsx");
        }

        // =================================================================
        // 3) DAILY SALES REPORT  ->  Daily-Sales-Report
        // =================================================================
        private async Task<DailySalesReportFilter> BuildDailySalesModelAsync(DateTime? reportDate, int branchId, int? outletId,string? UserId)
        {
            var model = new DailySalesReportFilter
            {
                ReportDate = reportDate ?? DateTime.Today,
                BranchId = branchId > 0 ? branchId : 1,
                OutletId = outletId,
                StaffId = UserId
            };
            model.DailySalesReport = await _DailySalesReportService.GetDailySalesReportAsync(
                model.ReportDate, model.BranchId, model.OutletId,model.StaffId);
            return model;
        }

        [Route("Daily-Sales-Report/Print-Pdf")]
        public async Task<IActionResult> DailySalesReportPrintPdf(DateTime? reportDate, int branchId, int? outletId,string? UserId)
        {
            var model = await BuildDailySalesModelAsync(reportDate, branchId, outletId,UserId);
            var html = await _viewRenderer.RenderViewToStringAsync("/Views/Reports/_PrintDailySalesPdf.cshtml", model);
            var pdfBytes = _pdfService.ConvertHtmlToPdf(html, $"Daily Sales Report {model.ReportDate:yyyy-MM-dd}");
            return File(pdfBytes, "application/pdf", $"DailySalesReport_{model.ReportDate:yyyyMMdd}.pdf");
        }

        // Daily Sales is 4 unrelated breakdowns, not one flat list -> multi-sheet export.
        [Route("Daily-Sales-Report/Export-Excel")]
        public async Task<IActionResult> DailySalesReportExportExcel(DateTime? reportDate, int branchId, int? outletId, string? UserId)
        {
            var model = await BuildDailySalesModelAsync(reportDate, branchId, outletId, UserId);
            var report = model.DailySalesReport;

            var bytes = _excelExportService.ExportMultiSheet(
                "Daily Sales Report", $"{model.ReportDate:yyyy-MM-dd}",
                ("Sales Summary", report.salesStatusAmountInfo),
                ("Payment Summary", report.salesPaymentInfos),
                ("Order Type Summary", report.salesOrderTypeAmountInfo),
                ("Token Type Summary", report.salesTokenTypeAmountInfo)
            );

            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"DailySalesReport_{model.ReportDate:yyyyMMdd}.xlsx");
        }

        // =================================================================
        // 4) IRD TRANSACTION REGISTER  ->  Ird-Transaction-Register_Report
        // =================================================================
        private async Task<IRDTransactionRegisterFilter> BuildIRDTransactionRegisterModelAsync(
            int branchId, DateTime? fromDate, DateTime? toDate, string? fiscalYear,string? UserId)
        {
            var model = new IRDTransactionRegisterFilter
            {
                BranchId = branchId,
                FromDate = fromDate ?? DateTime.Today,
                ToDate = toDate ?? DateTime.Today,
                FiscalYear = fiscalYear,
                UserId = UserId
            };
            model.Reports = await _IRDTransactionRegisterReportService.GetIRDTransactionRegisterReportAsync(
                model.BranchId, model.FromDate, model.ToDate, model.FiscalYear,model.UserId);
            return model;
        }

        [Route("Ird-Transaction-Register_Report/Print-Pdf")]
        public async Task<IActionResult> IRDTransactionRegisterReportPrintPdf(int branchId, DateTime? fromDate, DateTime? toDate, string? fiscalYear, string? UserId)
        {
            var model = await BuildIRDTransactionRegisterModelAsync(branchId, fromDate, toDate, fiscalYear,UserId);
            var html = await _viewRenderer.RenderViewToStringAsync("/Views/Reports/_PrintIRDTransactionRegisterPdf.cshtml", model);
            var pdfBytes = _pdfService.ConvertHtmlToPdf(html, $"IRD Transaction Register {model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
            return File(pdfBytes, "application/pdf", $"IRDTransactionRegister_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.pdf");
        }

        [Route("Ird-Transaction-Register_Report/Export-Excel")]
        public async Task<IActionResult> IRDTransactionRegisterReportExportExcel(int branchId, DateTime? fromDate, DateTime? toDate, string? fiscalYear, string? UserId)
        {
            var model = await BuildIRDTransactionRegisterModelAsync(branchId, fromDate, toDate, fiscalYear, UserId);
            var bytes = _excelExportService.Export(
                model.Reports, "IRD Register",
                "IRD Transaction Register Report", $"{model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"IRDTransactionRegister_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.xlsx");
        }

        // =================================================================
        // 5) ITEM CANCELLATION REPORT  ->  Items-Cancellation-Report
        // =================================================================
        private async Task<ItemCancellationReportViewModel> BuildItemCancellationModelAsync(
            DateTime? fromDate, DateTime? toDate, int branchId, int? outletId, string? UserId)
        {
            var model = new ItemCancellationReportViewModel
            {
                FromDate = fromDate ?? DateTime.Today,
                ToDate = toDate ?? DateTime.Today,
                BranchId = branchId,
                OutletId = outletId,
                UserId = UserId
            };
            model.Reports = await _ItemCancellationReportService.GetItemCancellationReportAsync(
                model.FromDate, model.ToDate, model.BranchId, model.OutletId, UserId);
            return model;
        }

        [Route("Items-Cancellation-Report/Print-Pdf")]
        public async Task<IActionResult> ItemCancellationReportPrintPdf(DateTime? fromDate, DateTime? toDate, int branchId, int? outletId, string? UserId)
        {
            var model = await BuildItemCancellationModelAsync(fromDate, toDate, branchId, outletId, UserId);
            var html = await _viewRenderer.RenderViewToStringAsync("/Views/Reports/_PrintItemCancellationPdf.cshtml", model);
            var pdfBytes = _pdfService.ConvertHtmlToPdf(html, $"Item Cancellation Report {model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
            return File(pdfBytes, "application/pdf", $"ItemCancellationReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.pdf");
        }

        [Route("Items-Cancellation-Report/Export-Excel")]
        public async Task<IActionResult> ItemCancellationReportExportExcel(DateTime? fromDate, DateTime? toDate, int branchId, int? outletId, string? UserId)
        {
            var model = await BuildItemCancellationModelAsync(fromDate, toDate, branchId, outletId, UserId);
            var bytes = _excelExportService.Export(
                model.Reports, "Item Cancellations",
                "Item Cancellation Report", $"{model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"ItemCancellationReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.xlsx");
        }

        // =================================================================
        // 6) ITEM SALE SUMMARY REPORT  ->  Item-Sales-Summary-Report
        // =================================================================
        private async Task<ItemSaleSummaryReportViewModel> BuildItemSaleSummaryModelAsync(
            DateTime? fromDate, DateTime? toDate, int branchId, int? menuHeaderId, int? outletId, string? UserId)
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
            model.Reports = await _ItemSaleSummaryReportService.GetItemSaleSummaryReportAsync(
                model.FromDate, model.ToDate, model.BranchId, model.MenuHeaderId, model.OutletId, model.UserId);
            return model;
        }

        [Route("Item-Sales-Summary-Report/Print-Pdf")]
        public async Task<IActionResult> ItemSaleSummaryReportPrintPdf(DateTime? fromDate, DateTime? toDate, int branchId, int? menuHeaderId, int? outletId , string? UserId)
        {
            var model = await BuildItemSaleSummaryModelAsync(fromDate, toDate, branchId, menuHeaderId, outletId, UserId);
            var html = await _viewRenderer.RenderViewToStringAsync("/Views/Reports/_PrintItemSaleSummaryPdf.cshtml", model);
            var pdfBytes = _pdfService.ConvertHtmlToPdf(html, $"Item Sale Summary {model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
            return File(pdfBytes, "application/pdf", $"ItemSaleSummaryReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.pdf");
        }

        [Route("Item-Sales-Summary-Report/Export-Excel")]
        public async Task<IActionResult> ItemSaleSummaryReportExportExcel(DateTime? fromDate, DateTime? toDate, int branchId, int? menuHeaderId, int? outletId, string? UserId)
        {
            var model = await BuildItemSaleSummaryModelAsync(fromDate, toDate, branchId, menuHeaderId, outletId, UserId);
            var bytes = _excelExportService.Export(
                model.Reports, "Item Sale Summary",
                "Item Sale Summary Report", $"{model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"ItemSaleSummaryReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.xlsx");
        }

        // =================================================================
        // 7) SALES DETAIL REPORT  ->  Sales-Detail-Report
        // =================================================================
        private async Task<SalesDetailReportViewModel> BuildSalesDetailModelAsync(
            DateTime? fromDate, DateTime? toDate, int branchId, int? outletId, string? orderType, int? menuId,string? UserId)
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
            model.Reports = await _SalesDetailReportService.GetSalesDetailReportAsync(
                model.FromDate, model.ToDate, model.BranchId, model.OutletId, model.OrderType, model.MenuId, model.UserId);
            return model;
        }

        [Route("Sales-Detail-Report/Print-Pdf")]
        public async Task<IActionResult> SalesDetailReportPrintPdf(DateTime? fromDate, DateTime? toDate, int branchId, int? outletId, string? orderType, int? menuId, string? UserId)
        {
            var model = await BuildSalesDetailModelAsync(fromDate, toDate, branchId, outletId, orderType, menuId, UserId);
            var html = await _viewRenderer.RenderViewToStringAsync("/Views/Reports/_PrintSalesDetailPdf.cshtml", model);
            var pdfBytes = _pdfService.ConvertHtmlToPdf(html, $"Sales Detail Report {model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
            return File(pdfBytes, "application/pdf", $"SalesDetailReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.pdf");
        }

        [Route("Sales-Detail-Report/Export-Excel")]
        public async Task<IActionResult> SalesDetailReportExportExcel(DateTime? fromDate, DateTime? toDate, int branchId, int? outletId, string? orderType, int? menuId, string? UserId)
        {
            var model = await BuildSalesDetailModelAsync(fromDate, toDate, branchId, outletId, orderType, menuId, UserId);
            var bytes = _excelExportService.Export(
                model.Reports, "Sales Detail",
                "Sales Detail Report", $"{model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"SalesDetailReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.xlsx");
        }

        // =================================================================
        // 8) SALES REGISTER REPORT  ->  Sales-Register-Report
        // =================================================================
        private async Task<SalesRegisterReportViewModel> BuildSalesRegisterModelAsync(
            DateTime? fromDate, DateTime? toDate, int branchId, int? outletId, string? UserId )
        {
            var model = new SalesRegisterReportViewModel
            {
                FromDate = fromDate ?? DateTime.Today,
                ToDate = toDate ?? DateTime.Today,
                BranchId = branchId,
                OutletId = outletId,
                UserId = UserId
            };
            model.Reports = await _SalesRegisterReportService.GetSalesRegisterReportAsync(
                model.FromDate, model.ToDate, model.BranchId, model.OutletId, UserId);
            return model;
        }

        [Route("Sales-Register-Report/Print-Pdf")]
        public async Task<IActionResult> SalesRegisterReportPrintPdf(DateTime? fromDate, DateTime? toDate, int branchId, int? outletId, string? UserId)
        {
            var model = await BuildSalesRegisterModelAsync(fromDate, toDate, branchId, outletId, UserId);
            var html = await _viewRenderer.RenderViewToStringAsync("/Views/Reports/_PrintSalesRegisterPdf.cshtml", model);
            var pdfBytes = _pdfService.ConvertHtmlToPdf(html, $"Sales Register Report {model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
            return File(pdfBytes, "application/pdf", $"SalesRegisterReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.pdf");
        }

        [Route("Sales-Register-Report/Export-Excel")]
        public async Task<IActionResult> SalesRegisterReportExportExcel(DateTime? fromDate, DateTime? toDate, int branchId, int? outletId, string? UserId)
        {
            var model = await BuildSalesRegisterModelAsync(fromDate, toDate, branchId, outletId, UserId);
            var bytes = _excelExportService.Export(
                model.Reports, "Sales Register",
                "Sales Register Report", $"{model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"SalesRegisterReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.xlsx");
        }

        // =================================================================
        // 9) SALES SUMMARY REPORT  ->  Sales-Summary-Report
        // =================================================================
        private async Task<SalesSummaryReportViewModel> BuildSalesSummaryModelAsync(
            DateTime? fromDate, DateTime? toDate, int branchId, int? outletId, string? orderType)
        {
            var model = new SalesSummaryReportViewModel
            {
                FromDate = fromDate ?? DateTime.Today,
                ToDate = toDate ?? DateTime.Today,
                BranchId = branchId,
                Outletid = outletId,
                OrderType = orderType
            };
            model.Reports = await _SalesSummaryReportService.GetSalesSummaryReportAsync(
                model.FromDate, model.ToDate, model.BranchId, model.Outletid, model.OrderType);
            return model;
        }

        [Route("Sales-Summary-Report/Print-Pdf")]
        public async Task<IActionResult> SalesSummaryReportPrintPdf(DateTime? fromDate, DateTime? toDate, int branchId, int? outletId, string? orderType = null)
        {
            var model = await BuildSalesSummaryModelAsync(fromDate, toDate, branchId, outletId, orderType);
            var html = await _viewRenderer.RenderViewToStringAsync("/Views/Reports/_PrintSalesSummaryPdf.cshtml", model);
            var pdfBytes = _pdfService.ConvertHtmlToPdf(html, $"Sales Summary Report {model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
            return File(pdfBytes, "application/pdf", $"SalesSummaryReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.pdf");
        }

        [Route("Sales-Summary-Report/Export-Excel")]
        public async Task<IActionResult> SalesSummaryReportExportExcel(DateTime? fromDate, DateTime? toDate, int branchId, int? outletId, string? orderType = null)
        {
            var model = await BuildSalesSummaryModelAsync(fromDate, toDate, branchId, outletId, orderType);
            var bytes = _excelExportService.Export(
                model.Reports, "Sales Summary",
                "Sales Summary Report", $"{model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"SalesSummaryReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.xlsx");
        }
    }
}
