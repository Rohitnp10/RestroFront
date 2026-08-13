//// =====================================================================================
//// HOW TO USE THIS FILE
//// =====================================================================================
//// This is NOT a drop-in partial class (constructor injection can't safely be split
//// across partials). Instead:
////   1. Add the 3 new fields + constructor params shown below to your existing
////      controller (the same one that already has _viewRenderer / _pdfService,
////      or wherever these report actions currently live).
////   2. Replace each existing action's inline model-building code with a private
////      Build...ModelAsync helper (shown per report) - the GET view, the PDF action,
////      and the Excel action all reuse the exact same helper, so filters/queries
////      never drift between the 3 outputs.
////   3. Add the two new actions per report (Print-Pdf / Export-Excel).
////   4. Create the matching "_Print{Report}Pdf.cshtml" partial views (same idea as
////      your existing _PrintDayBookPdf.cshtml) - point CSHTML paths below at wherever
////      you keep them.
//// =====================================================================================

//using Microsoft.AspNetCore.Mvc;
//using RestroFront.Helpers;
//using RestroFront.Interfaces;
//using RestroFront.Interfaces.Setup;

//namespace RestroFront.Controllers
//{
//    public partial class ReportsController : Controller
//    {
//        // ---- add these alongside your existing report service fields ----
//        private readonly IRazorViewToStringRenderer _viewRenderer;
//        private readonly IPdfService _pdfService;
//        private readonly IExcelExportServicee _excelExportService;
//        private readonly IBillInfoService _BillInfoService;
//        private readonly ICashierDaySummaryReportService _CashierDaySummaryReportService;
//        private readonly IDailySalesReportService _DailySalesReportService;
//        private readonly IIRDTransactionRegisterReportService _IRDTransactionRegisterReportService;
//        private readonly IItemCancellationReportService _ItemCancellationReportService;
//        private readonly IItemSaleSummaryReportService _ItemSaleSummaryReportService;
//        private readonly ISalesDetailReportService _SalesDetailReportService;
//        private readonly ISalesRegisterReportService _SalesRegisterReportService;
//        private readonly ISalesSummaryReportService _SalesSummaryReportService;

//        public ReportsController(IRazorViewToStringRenderer viewRenderer, IPdfService pdfService, IExcelExportServicee excelExportService, IBillInfoService billInfoService, ICashierDaySummaryReportService cashierDaySummaryReportService, IDailySalesReportService dailySalesReportService, IIRDTransactionRegisterReportService iRDTransactionRegisterReportService, IItemCancellationReportService itemCancellationReportService, IItemSaleSummaryReportService itemSaleSummaryReportService, ISalesDetailReportService salesDetailReportService, ISalesRegisterReportService salesRegisterReportService, ISalesSummaryReportService salesSummaryReportService)
//        {
//            _viewRenderer = viewRenderer;
//            _pdfService = pdfService;
//            _excelExportService = excelExportService;
//            _BillInfoService = billInfoService;
//            _CashierDaySummaryReportService = cashierDaySummaryReportService;
//            _DailySalesReportService = dailySalesReportService;
//            _IRDTransactionRegisterReportService = iRDTransactionRegisterReportService;
//            _ItemCancellationReportService = itemCancellationReportService;
//            _ItemSaleSummaryReportService = itemSaleSummaryReportService;
//            _SalesDetailReportService = salesDetailReportService;
//            _SalesRegisterReportService = salesRegisterReportService;
//            _SalesSummaryReportService = salesSummaryReportService;
//        }


//        // add IRazorViewToStringRenderer, IPdfService, IExcelExportService
//        // as extra constructor parameters and assign them here, alongside
//        // your existing service assignments.

//        // =================================================================
//        // 1) BILL INFO REPORT  ->  Bill-Report
//        // =================================================================
//        private async Task<BillInfoViewModel> BuildBillInfoModelAsync(DateTime? fromDate, DateTime? toDate, int? billId)
//        {
//            if (billId == 0) billId = null;

//            var model = new BillInfoViewModel
//            {
//                FromDate = fromDate ?? DateTime.Today,
//                ToDate = toDate ?? DateTime.Today,
//                BillId = billId
//            };

//            model.Bill = await _BillInfoService.GetBillInfoAsync(model.FromDate, model.ToDate, model.BillId);
//            return model;
//        }

//        //[Route("Bill-Report")]
//        //public async Task<IActionResult> BillInfo(DateTime? fromDate, DateTime? toDate, int? billId)
//        //{
//        //    var model = await BuildBillInfoModelAsync(fromDate, toDate, billId);
//        //    return View(model);
//        //}

//        [Route("Bill-Report/Print-Pdf")]
//        public async Task<IActionResult> BillInfoPrintPdf(DateTime? fromDate, DateTime? toDate, int? billId)
//        {
//            var model = await BuildBillInfoModelAsync(fromDate, toDate, billId);
//            var html = await _viewRenderer.RenderViewToStringAsync("/Views/Reports/_PrintBillInfoPdf.cshtml", model);
//            var pdfBytes = _pdfService.ConvertHtmlToPdf(html, $"Bill Report {model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
//            return File(pdfBytes, "application/pdf", $"BillReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.pdf");
//        }

//        [Route("Bill-Report/Export-Excel")]
//        public async Task<IActionResult> BillInfoExportExcel(DateTime? fromDate, DateTime? toDate, int? billId)
//        {
//            var model = await BuildBillInfoModelAsync(fromDate, toDate, billId);
//            var bytes = _excelExportService.Export(
//                model.Bill, "Bill Report",
//                "Bill Report", $"{model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
//            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
//                $"BillReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.xlsx");
//        }

//        // =================================================================
//        // 2) CASHIER DAY SUMMARY  ->  Cashier-Sales-Summary
//        // =================================================================
//        private async Task<CashierDaySummaryReportFilter> BuildCashierDaySummaryModelAsync(DateTime? reportDate, int branchId, int? outletId)
//        {
//            var model = new CashierDaySummaryReportFilter
//            {
//                ReportDate = reportDate ?? DateTime.Today,
//                BranchId = branchId > 0 ? branchId : 1,
//                OutletId = outletId
//            };
//            model.CashierDaySummaryReport = await _CashierDaySummaryReportService.GetCashierDaySummaryReportAsync(
//                model.ReportDate, model.BranchId, model.OutletId);
//            return model;
//        }

//        //[Route("Cashier-Sales-Summary")]
//        //public async Task<IActionResult> CashierDaySummaryReport(DateTime? reportDate, int branchId, int? outletId)
//        //{
//        //    var model = await BuildCashierDaySummaryModelAsync(reportDate, branchId, outletId);
//        //    return View("CashierDaySummaryReport", model);
//        //}

//        [Route("Cashier-Sales-Summary/Print-Pdf")]
//        public async Task<IActionResult> CashierDaySummaryReportPrintPdf(DateTime? reportDate, int branchId, int? outletId)
//        {
//            var model = await BuildCashierDaySummaryModelAsync(reportDate, branchId, outletId);
//            var html = await _viewRenderer.RenderViewToStringAsync("/Views/Reports/_PrintCashierDaySummaryPdf.cshtml", model);
//            var pdfBytes = _pdfService.ConvertHtmlToPdf(html, $"Cashier Day Summary {model.ReportDate:yyyy-MM-dd}");
//            return File(pdfBytes, "application/pdf", $"CashierDaySummary_{model.ReportDate:yyyyMMdd}.pdf");
//        }

//        [Route("Cashier-Sales-Summary/Export-Excel")]
//        public async Task<IActionResult> CashierDaySummaryReportExportExcel(DateTime? reportDate, int branchId, int? outletId)
//        {
//            var model = await BuildCashierDaySummaryModelAsync(reportDate, branchId, outletId);
//            var bytes = _excelExportService.Export(
//                model.CashierDaySummaryReport, "Cashier Summary",
//                "Cashier Day Summary", $"{model.ReportDate:yyyy-MM-dd}");
//            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
//                $"CashierDaySummary_{model.ReportDate:yyyyMMdd}.xlsx");
//        }

//        // =================================================================
//        // 3) DAILY SALES REPORT  ->  Daily-Sales-Report
//        // =================================================================
//        private async Task<DailySalesReportFilter> BuildDailySalesModelAsync(DateTime? reportDate, int branchId, int? outletId)
//        {
//            var model = new DailySalesReportFilter
//            {
//                ReportDate = reportDate ?? DateTime.Today,
//                BranchId = branchId > 0 ? branchId : 1,
//                OutletId = outletId
//            };
//            model.DailySalesReport = await _DailySalesReportService.GetDailySalesReportAsync(
//                model.ReportDate, model.BranchId, model.OutletId);
//            return model;
//        }

//        //[Route("Daily-Sales-Report")]
//        //public async Task<IActionResult> DailySalesReport(DateTime? reportDate, int branchId, int? outletId)
//        //{
//        //    var model = await BuildDailySalesModelAsync(reportDate, branchId, outletId);
//        //    return View(model);
//        //}

//        [Route("Daily-Sales-Report/Print-Pdf")]
//        public async Task<IActionResult> DailySalesReportPrintPdf(DateTime? reportDate, int branchId, int? outletId)
//        {
//            var model = await BuildDailySalesModelAsync(reportDate, branchId, outletId);
//            var html = await _viewRenderer.RenderViewToStringAsync("/Views/Reports/_PrintDailySalesPdf.cshtml", model);
//            var pdfBytes = _pdfService.ConvertHtmlToPdf(html, $"Daily Sales Report {model.ReportDate:yyyy-MM-dd}");
//            return File(pdfBytes, "application/pdf", $"DailySalesReport_{model.ReportDate:yyyyMMdd}.pdf");
//        }

//        [Route("Daily-Sales-Report/Export-Excel")]
//        public async Task<IActionResult> DailySalesReportExportExcel(DateTime? reportDate, int branchId, int? outletId)
//        {
//            var model = await BuildDailySalesModelAsync(reportDate, branchId, outletId);
//            var bytes = _excelExportService.Export(
//                model.DailySalesReport, "Daily Sales",
//                "Daily Sales Report", $"{model.ReportDate:yyyy-MM-dd}");
//            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
//                $"DailySalesReport_{model.ReportDate:yyyyMMdd}.xlsx");
//        }

//        // =================================================================
//        // 4) IRD TRANSACTION REGISTER  ->  Ird-Transaction-Register_Report
//        // =================================================================
//        private async Task<IRDTransactionRegisterFilter> BuildIRDTransactionRegisterModelAsync(
//            int branchId, DateTime? fromDate, DateTime? toDate, string? fiscalYear)
//        {
//            var model = new IRDTransactionRegisterFilter
//            {
//                BranchId = branchId,
//                FromDate = fromDate ?? DateTime.Today,
//                ToDate = toDate ?? DateTime.Today,
//                FiscalYear = fiscalYear
//            };
//            model.Reports = await _IRDTransactionRegisterReportService.GetIRDTransactionRegisterReportAsync(
//                model.BranchId, model.FromDate, model.ToDate, model.FiscalYear);
//            return model;
//        }

//        //[Route("Ird-Transaction-Register_Report")]
//        //public async Task<IActionResult> IRDTransactionRegisterReport(int branchId, DateTime? fromDate, DateTime? toDate, string? fiscalYear)
//        //{
//        //    var model = await BuildIRDTransactionRegisterModelAsync(branchId, fromDate, toDate, fiscalYear);
//        //    return View(model);
//        //}

//        [Route("Ird-Transaction-Register_Report/Print-Pdf")]
//        public async Task<IActionResult> IRDTransactionRegisterReportPrintPdf(int branchId, DateTime? fromDate, DateTime? toDate, string? fiscalYear)
//        {
//            var model = await BuildIRDTransactionRegisterModelAsync(branchId, fromDate, toDate, fiscalYear);
//            var html = await _viewRenderer.RenderViewToStringAsync("/Views/Reports/_PrintIRDTransactionRegisterPdf.cshtml", model);
//            var pdfBytes = _pdfService.ConvertHtmlToPdf(html, $"IRD Transaction Register {model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
//            return File(pdfBytes, "application/pdf", $"IRDTransactionRegister_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.pdf");
//        }

//        [Route("Ird-Transaction-Register_Report/Export-Excel")]
//        public async Task<IActionResult> IRDTransactionRegisterReportExportExcel(int branchId, DateTime? fromDate, DateTime? toDate, string? fiscalYear)
//        {
//            var model = await BuildIRDTransactionRegisterModelAsync(branchId, fromDate, toDate, fiscalYear);
//            var bytes = _excelExportService.Export(
//                model.Reports, "IRD Register",
//                "IRD Transaction Register Report", $"{model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
//            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
//                $"IRDTransactionRegister_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.xlsx");
//        }

//        // =================================================================
//        // 5) ITEM CANCELLATION REPORT  ->  Items-Cancellation-Report
//        // =================================================================
//        private async Task<ItemCancellationReportViewModel> BuildItemCancellationModelAsync(
//            DateTime? fromDate, DateTime? toDate, int branchId, int? outletId)
//        {
//            var model = new ItemCancellationReportViewModel
//            {
//                FromDate = fromDate ?? DateTime.Today,
//                ToDate = toDate ?? DateTime.Today,
//                BranchId = branchId,
//                OutletId = outletId
//            };
//            model.Reports = await _ItemCancellationReportService.GetItemCancellationReportAsync(
//                model.FromDate, model.ToDate, model.BranchId, model.OutletId);
//            return model;
//        }

//        //[Route("Items-Cancellation-Report")]
//        //public async Task<IActionResult> ItemCancellationReport(DateTime? fromDate, DateTime? toDate, int branchId, int? outletId)
//        //{
//        //    var model = await BuildItemCancellationModelAsync(fromDate, toDate, branchId, outletId);
//        //    return View(model);
//        //}

//        [Route("Items-Cancellation-Report/Print-Pdf")]
//        public async Task<IActionResult> ItemCancellationReportPrintPdf(DateTime? fromDate, DateTime? toDate, int branchId, int? outletId)
//        {
//            var model = await BuildItemCancellationModelAsync(fromDate, toDate, branchId, outletId);
//            var html = await _viewRenderer.RenderViewToStringAsync("/Views/Reports/_PrintItemCancellationPdf.cshtml", model);
//            var pdfBytes = _pdfService.ConvertHtmlToPdf(html, $"Item Cancellation Report {model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
//            return File(pdfBytes, "application/pdf", $"ItemCancellationReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.pdf");
//        }

//        [Route("Items-Cancellation-Report/Export-Excel")]
//        public async Task<IActionResult> ItemCancellationReportExportExcel(DateTime? fromDate, DateTime? toDate, int branchId, int? outletId)
//        {
//            var model = await BuildItemCancellationModelAsync(fromDate, toDate, branchId, outletId);
//            var bytes = _excelExportService.Export(
//                model.Reports, "Item Cancellations",
//                "Item Cancellation Report", $"{model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
//            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
//                $"ItemCancellationReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.xlsx");
//        }

//        // =================================================================
//        // 6) ITEM SALE SUMMARY REPORT  ->  Item-Sales-Summary-Report
//        // =================================================================
//        private async Task<ItemSaleSummaryReportViewModel> BuildItemSaleSummaryModelAsync(
//            DateTime? fromDate, DateTime? toDate, int branchId, int? menuHeaderId, int? outletId)
//        {
//            var model = new ItemSaleSummaryReportViewModel
//            {
//                FromDate = fromDate ?? DateTime.Today,
//                ToDate = toDate ?? DateTime.Today,
//                BranchId = branchId,
//                MenuHeaderId = menuHeaderId,
//                OutletId = outletId
//            };
//            model.Reports = await _ItemSaleSummaryReportService.GetItemSaleSummaryReportAsync(
//                model.FromDate, model.ToDate, model.BranchId, model.MenuHeaderId, model.OutletId);
//            return model;
//        }

//        //[Route("Item-Sales-Summary-Report")]
//        //public async Task<IActionResult> ItemSaleSummaryReport(DateTime? fromDate, DateTime? toDate, int branchId, int? menuHeaderId, int? outletId)
//        //{
//        //    var model = await BuildItemSaleSummaryModelAsync(fromDate, toDate, branchId, menuHeaderId, outletId);
//        //    return View(model);
//        //}

//        [Route("Item-Sales-Summary-Report/Print-Pdf")]
//        public async Task<IActionResult> ItemSaleSummaryReportPrintPdf(DateTime? fromDate, DateTime? toDate, int branchId, int? menuHeaderId, int? outletId)
//        {
//            var model = await BuildItemSaleSummaryModelAsync(fromDate, toDate, branchId, menuHeaderId, outletId);
//            var html = await _viewRenderer.RenderViewToStringAsync("/Views/Reports/_PrintItemSaleSummaryPdf.cshtml", model);
//            var pdfBytes = _pdfService.ConvertHtmlToPdf(html, $"Item Sale Summary {model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
//            return File(pdfBytes, "application/pdf", $"ItemSaleSummaryReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.pdf");
//        }

//        [Route("Item-Sales-Summary-Report/Export-Excel")]
//        public async Task<IActionResult> ItemSaleSummaryReportExportExcel(DateTime? fromDate, DateTime? toDate, int branchId, int? menuHeaderId, int? outletId)
//        {
//            var model = await BuildItemSaleSummaryModelAsync(fromDate, toDate, branchId, menuHeaderId, outletId);
//            var bytes = _excelExportService.Export(
//                model.Reports, "Item Sale Summary",
//                "Item Sale Summary Report", $"{model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
//            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
//                $"ItemSaleSummaryReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.xlsx");
//        }

//        // =================================================================
//        // 7) SALES DETAIL REPORT  ->  Sales-Detail-Report
//        // =================================================================
//        private async Task<SalesDetailReportViewModel> BuildSalesDetailModelAsync(
//            DateTime? fromDate, DateTime? toDate, int branchId, int? outletId, string? orderType, int? menuId)
//        {
//            var model = new SalesDetailReportViewModel
//            {
//                FromDate = fromDate ?? DateTime.Today,
//                ToDate = toDate ?? DateTime.Today,
//                BranchId = branchId,
//                OutletId = outletId,
//                OrderType = orderType,
//                MenuId = menuId
//            };
//            model.Reports = await _SalesDetailReportService.GetSalesDetailReportAsync(
//                model.FromDate, model.ToDate, model.BranchId, model.OutletId, model.OrderType, model.MenuId);
//            return model;
//        }

//        //[Route("Sales-Detail-Report")]
//        //public async Task<IActionResult> SalesDetailReport(DateTime? fromDate, DateTime? toDate, int branchId, int? outletId, string? orderType, int? menuId)
//        //{
//        //    var model = await BuildSalesDetailModelAsync(fromDate, toDate, branchId, outletId, orderType, menuId);
//        //    return View(model);
//        //}

//        [Route("Sales-Detail-Report/Print-Pdf")]
//        public async Task<IActionResult> SalesDetailReportPrintPdf(DateTime? fromDate, DateTime? toDate, int branchId, int? outletId, string? orderType, int? menuId)
//        {
//            var model = await BuildSalesDetailModelAsync(fromDate, toDate, branchId, outletId, orderType, menuId);
//            var html = await _viewRenderer.RenderViewToStringAsync("/Views/Reports/_PrintSalesDetailPdf.cshtml", model);
//            var pdfBytes = _pdfService.ConvertHtmlToPdf(html, $"Sales Detail Report {model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
//            return File(pdfBytes, "application/pdf", $"SalesDetailReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.pdf");
//        }

//        [Route("Sales-Detail-Report/Export-Excel")]
//        public async Task<IActionResult> SalesDetailReportExportExcel(DateTime? fromDate, DateTime? toDate, int branchId, int? outletId, string? orderType, int? menuId)
//        {
//            var model = await BuildSalesDetailModelAsync(fromDate, toDate, branchId, outletId, orderType, menuId);
//            var bytes = _excelExportService.Export(
//                model.Reports, "Sales Detail",
//                "Sales Detail Report", $"{model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
//            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
//                $"SalesDetailReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.xlsx");
//        }

//        // =================================================================
//        // 8) SALES REGISTER REPORT  ->  Sales-Register-Report
//        // =================================================================
//        private async Task<SalesRegisterReportViewModel> BuildSalesRegisterModelAsync(
//            DateTime? fromDate, DateTime? toDate, int branchId, int? outletId)
//        {
//            var model = new SalesRegisterReportViewModel
//            {
//                FromDate = fromDate ?? DateTime.Today,
//                ToDate = toDate ?? DateTime.Today,
//                BranchId = branchId,
//                OutletId = outletId
//            };
//            model.Reports = await _SalesRegisterReportService.GetSalesRegisterReportAsync(
//                model.FromDate, model.ToDate, model.BranchId, model.OutletId);
//            return model;
//        }

//        //[Route("Sales-Register-Report")]
//        //public async Task<IActionResult> SalesRegisterReport(DateTime? fromDate, DateTime? toDate, int branchId, int? outletId)
//        //{
//        //    var model = await BuildSalesRegisterModelAsync(fromDate, toDate, branchId, outletId);
//        //    return View(model);
//        //}

//        [Route("Sales-Register-Report/Print-Pdf")]
//        public async Task<IActionResult> SalesRegisterReportPrintPdf(DateTime? fromDate, DateTime? toDate, int branchId, int? outletId)
//        {
//            var model = await BuildSalesRegisterModelAsync(fromDate, toDate, branchId, outletId);
//            var html = await _viewRenderer.RenderViewToStringAsync("/Views/Reports/_PrintSalesRegisterPdf.cshtml", model);
//            var pdfBytes = _pdfService.ConvertHtmlToPdf(html, $"Sales Register Report {model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
//            return File(pdfBytes, "application/pdf", $"SalesRegisterReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.pdf");
//        }

//        [Route("Sales-Register-Report/Export-Excel")]
//        public async Task<IActionResult> SalesRegisterReportExportExcel(DateTime? fromDate, DateTime? toDate, int branchId, int? outletId)
//        {
//            var model = await BuildSalesRegisterModelAsync(fromDate, toDate, branchId, outletId);
//            var bytes = _excelExportService.Export(
//                model.Reports, "Sales Register",
//                "Sales Register Report", $"{model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
//            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
//                $"SalesRegisterReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.xlsx");
//        }

//        // =================================================================
//        // 9) SALES SUMMARY REPORT  ->  Sales-Summary-Report
//        // =================================================================
//        private async Task<SalesSummaryReportViewModel> BuildSalesSummaryModelAsync(
//            DateTime? fromDate, DateTime? toDate, int branchId, int? outletId, string? orderType)
//        {
//            var model = new SalesSummaryReportViewModel
//            {
//                FromDate = fromDate ?? DateTime.Today,
//                ToDate = toDate ?? DateTime.Today,
//                BranchId = branchId,
//                Outletid = outletId,
//                OrderType = orderType
//            };
//            model.Reports = await _SalesSummaryReportService.GetSalesSummaryReportAsync(
//                model.FromDate, model.ToDate, model.BranchId, model.Outletid, model.OrderType);
//            return model;
//        }

//        //[Route("Sales-Summary-Report")]
//        //public async Task<IActionResult> SalesSummaryReport(DateTime? fromDate, DateTime? toDate, int branchId, int? outletId, string? orderType = null)
//        //{
//        //    var model = await BuildSalesSummaryModelAsync(fromDate, toDate, branchId, outletId, orderType);
//        //    return View(model);
//        //}

//        [Route("Sales-Summary-Report/Print-Pdf")]
//        public async Task<IActionResult> SalesSummaryReportPrintPdf(DateTime? fromDate, DateTime? toDate, int branchId, int? outletId, string? orderType = null)
//        {
//            var model = await BuildSalesSummaryModelAsync(fromDate, toDate, branchId, outletId, orderType);
//            var html = await _viewRenderer.RenderViewToStringAsync("/Views/Reports/_PrintSalesSummaryPdf.cshtml", model);
//            var pdfBytes = _pdfService.ConvertHtmlToPdf(html, $"Sales Summary Report {model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
//            return File(pdfBytes, "application/pdf", $"SalesSummaryReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.pdf");
//        }

//        [Route("Sales-Summary-Report/Export-Excel")]
//        public async Task<IActionResult> SalesSummaryReportExportExcel(DateTime? fromDate, DateTime? toDate, int branchId, int? outletId, string? orderType = null)
//        {
//            var model = await BuildSalesSummaryModelAsync(fromDate, toDate, branchId, outletId, orderType);
//            var bytes = _excelExportService.Export(
//                model.Reports, "Sales Summary",
//                "Sales Summary Report", $"{model.FromDate:yyyy-MM-dd} to {model.ToDate:yyyy-MM-dd}");
//            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
//                $"SalesSummaryReport_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.xlsx");
//        }
//    }
//}
