using RestaurantManagementSystem.Application.DTOs.Reports_Dto.Bank;

namespace RestroFront.Models
{
    /// <summary>
    /// Thin wrapper around your existing BankReportSummaryDto (Summary + Transactions)
    /// so the print views have a BranchName/ReportDate header to show, same idea as
    /// DayBookPrintDto.
    /// </summary>
    public class BankReportPrintDto
    {
        public DateTime ReportDate { get; set; }
        public string BranchName { get; set; } = "";

        public List<BankSummaryReportDto> Summary { get; set; } = new();
        public List<BankTransactionReportDto> Transactions { get; set; } = new();
    }
}
