using System;
using System.Collections.Generic;
using System.Text;


public class DayBooksReportFilter
{
    public DateTime ReportDate { get; set; } = DateTime.Today;
    public int BranchId { get; set; }
    public string? Userid { get; set; }
    public DayBookReportDto DayBooksReport { get; set; } = new();
}
public class DayBookReportDto
{
    public DayBookReportSummaryDto Summary { get; set; } = new();
    public List<DayBookTransactionDto> Transactions { get; set; } = new();
}

public class DayBookReportSummaryDto
{
    public decimal OpeningBalance { get; set; }
    public decimal TotalCashIn { get; set; }
    public decimal TotalCashOut { get; set; }
    public decimal TotalCreditPay { get; set; }
    public decimal ClosingBalance { get; set; }
}
public class DayBookTransactionDto
{
    public DateTime TxnDate { get; set; }

    public string Particulars { get; set; } = string.Empty;

    public string? RefNo { get; set; }

    public decimal CashIn { get; set; }

    public decimal CashOut { get; set; }

    public decimal CreditPay { get; set; }
}