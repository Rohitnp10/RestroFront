using System.Collections;

namespace RestroFront.Helpers
{
    /// <summary>
    /// One generic export service used by EVERY report in the app.
    /// It reflects over whatever row type you give it, so you never have to
    /// hand-map columns per report (unless you want custom headers/format,
    /// which you can add via [Display(Name = "...")] on the DTO property).
    /// </summary>
    public interface IExcelExportService
    {
        /// <summary>
        /// Single-sheet export - use when the report is one flat list
        /// (Sales Summary, Sales Register, Sales Detail, Item Sale Summary,
        /// Item Cancellation, IRD Transaction Register, Bill Report).
        /// </summary>
        /// <param name="data">The report rows (e.g. model.Reports, model.Bill)</param>
        /// <param name="sheetName">Excel tab name (max 31 chars, auto-sanitized)</param>
        /// <param name="reportTitle">Big bold title printed above the table</param>
        /// <param name="subTitle">Optional line under the title (e.g. date range / branch)</param>
        byte[] Export<T>(IEnumerable<T> data, string sheetName, string reportTitle, string? subTitle = null);

        /// <summary>
        /// Multi-sheet export - use for reports made up of several unrelated sub-lists
        /// (Daily Sales Report's payment/status/order-type/token-type breakdowns,
        /// Cashier Day Summary's calculations/bills/total). Each tuple becomes its own
        /// worksheet tab. Wrap single "summary" objects (not naturally a list) in a
        /// 1-item array, e.g. `new[] { model.CashierDaySummaryReport.BillCalculations }`.
        /// </summary>
        /// <param name="reportTitle">Workbook-level title shown atop every sheet</param>
        /// <param name="subTitle">Optional line under the title (e.g. date / branch)</param>
        /// <param name="sections">(sheet name, row collection) pairs, one per tab</param>
        byte[] ExportMultiSheet(string reportTitle, string? subTitle, params (string SheetName, IEnumerable Data)[] sections);
    }
}
