using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagementSystem.Application.DTOs.Reports_Dto.Bank;

public class BankReportReportFilter
{
    public DateTime ReportDate { get; set; } = DateTime.Today;
    public int BranchId { get; set; }
    public BankReportSummaryDto BankReport { get; set; } = new();
}

public class BankReportSummaryDto
{
    public List<BankSummaryReportDto> Summary { get; set; } = new();

    public List<BankTransactionReportDto> Transactions { get; set; } = new();
}


public class BankSummaryReportDto
{
    public int BankId { get; set; }

    public string BankName { get; set; } = string.Empty;

    public decimal OpeningBalance { get; set; }

    public decimal TotalBankIn { get; set; }

    public decimal TotalBankOut { get; set; }

    public decimal ClosingBalance { get; set; }
}


public class BankTransactionReportDto
{
    public int BankId { get; set; }

    public string BankName { get; set; } = string.Empty;

    public DateTime TxnDate { get; set; }

    public string Particulars { get; set; } = string.Empty;

    public decimal BankIn { get; set; }

    public decimal BankOut { get; set; }

    public string? Remarks { get; set; }
}