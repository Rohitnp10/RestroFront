using System;
using System.Collections.Generic;
using System.Text;


public class DailySalesReportDto
{
    public List<SalesPaymentInfo> salesPaymentInfos { get; set; } = new();
    public List<SalesStatusAmountInfo> salesStatusAmountInfo { get; set; } = new();
    public List<SalesOrderTypeAmountInfo> salesOrderTypeAmountInfo { get; set; } = new();
    public List<SalesTokenTypeAmountInfo> salesTokenTypeAmountInfo { get; set; } = new();

}


public class SalesPaymentInfo
{
    public string PaymentName { get; set; } = string.Empty;
    public int Bills { get; set; }
    public decimal Amount { get; set; }
}

public class SalesStatusAmountInfo
{
    public DateTime ReportDate { get; set; }
    public decimal TotalSales { get; set; }
    public decimal Cancelled { get; set; }
    public decimal Complimentary { get; set; }
    public decimal Returned { get; set; }
}

public class SalesOrderTypeAmountInfo
{
    public string OrderType { get; set; } = string.Empty;
    public int Orders { get; set; }
    public decimal Amount { get; set; }

}


public class DailySalesReportFilter
{
    public DateTime ReportDate { get; set; } = DateTime.Today;
    public int BranchId { get; set; }
    public int? OutletId { get; set; }
    public string? StaffId { get; set; }
    public DailySalesReportDto DailySalesReport { get; set; } = new();

}

public class SalesTokenTypeAmountInfo
{
    public int TokenTypeId { get; set; }
    public string TokenType { get; set; }
    public decimal TotalItems { get; set; }
    public decimal TotalQuantity { get; set; }
    public decimal TotalAmount { get; set; }
}
