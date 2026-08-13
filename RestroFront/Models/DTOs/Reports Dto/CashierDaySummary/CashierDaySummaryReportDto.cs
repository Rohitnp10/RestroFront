using System;
using System.Collections.Generic;
using System.Text;

public class CashierDaySummaryReportFilter
{
    public DateTime ReportDate { get; set; } = DateTime.Today;
    public int BranchId { get; set; }
    public int? OutletId { get; set; }
    public CashierDaySummaryReportDto CashierDaySummaryReport { get; set; } = new();

}


public class CashierDaySummaryReportDto
{
    public CashierDayBIllCalculationDto BillCalculations { get; set; } = new CashierDayBIllCalculationDto();
    public List<CashierDaySummaryBillDto> Bills { get; set; } = new List<CashierDaySummaryBillDto>();
    public CashierDaySummaryTotalDto Total { get; set; } = new CashierDaySummaryTotalDto();
}

public class CashierDayBIllCalculationDto
{
    public decimal TotalSales { get; set; }
    public decimal Discount { get; set; }
    public decimal Taxable { get; set; }
    public decimal Vat { get; set; }
    public decimal TotalNetSales { get; set; }

    public decimal Cash { get; set; }
    public decimal Epay { get; set; }
    public decimal PosCard { get; set; }
    public decimal Credit { get; set; }
}

public class CashierDaySummaryBillDto
{
    public string BillNo { get; set; } = string.Empty;

    public string OrderNo { get; set; } = string.Empty;

    public decimal GTotal { get; set; }

    public string Mode { get; set; } = string.Empty;
}

public class CashierDaySummaryTotalDto
{
    public int TotalBills { get; set; }

    public decimal GTotal { get; set; }
}