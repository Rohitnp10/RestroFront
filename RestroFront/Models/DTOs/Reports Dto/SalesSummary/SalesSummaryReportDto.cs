using System;
using System.Collections.Generic;
using System.Text;

public class SalesSummaryReportDto
{
    public DateTime SaleDate { get; set; }

    public int TotalOrders { get; set; }

    public decimal GrossSales { get; set; }

    public decimal TotalDiscount { get; set; }

    public decimal TotalTaxableAmount { get; set; }

    public decimal TotalTax { get; set; }

    public decimal NetSales { get; set; }

    public decimal AverageBillValue { get; set; }
}

public class SalesSummaryReportViewModel
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public int BranchId { get; set; }
    public int? Outletid { get; set; }
    public string? OrderType { get; set; }
    public string? UserId { get; set; }
    public List<SalesSummaryReportDto> Reports { get; set; } = new List<SalesSummaryReportDto>();
}