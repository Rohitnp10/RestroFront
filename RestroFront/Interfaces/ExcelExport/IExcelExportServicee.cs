namespace RestroFront.Interfaces
{
    /// <summary>
    /// One generic export service used by EVERY report in the app.
    /// It reflects over whatever row type you give it, so you never have to
    /// hand-map columns per report (unless you want custom headers/format,
    /// which you can add via [Display(Name = "...")] on the DTO property).
    /// </summary>
    public interface IExcelExportServicee
    {
        /// <param name="data">The report rows (e.g. model.Reports, model.Bill, etc.)</param>
        /// <param name="sheetName">Excel tab name (max 31 chars, auto-sanitized)</param>
        /// <param name="reportTitle">Big bold title printed above the table</param>
        /// <param name="subTitle">Optional line under the title (e.g. date range / branch)</param>
        byte[] Export<T>(IEnumerable<T> data, string sheetName, string reportTitle, string? subTitle = null);
    }
}
