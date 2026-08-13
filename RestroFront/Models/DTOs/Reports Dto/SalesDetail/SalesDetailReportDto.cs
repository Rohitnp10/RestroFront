using System;
using System.Collections.Generic;
using System.Text;

public class SalesDetailReportDto
{
    public int OrdersId { get; set; }

    public string OrderNo { get; set; } = string.Empty;

    public DateTime SaleDate { get; set; }

    public string BillNo { get; set; } = string.Empty;

    public string OutletName { get; set; } = string.Empty;

    public string TableName { get; set; } = string.Empty;

    public string OrderType { get; set; } = string.Empty;

    public string? CustomerName { get; set; }

    public string? ContactNo { get; set; }

    public string ItemName { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal NetAmount { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public bool IsComplimentary { get; set; }
}

public class SalesDetailReportViewModel
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public int BranchId { get; set; }
    public int? OutletId { get; set; }
    public string? UserId { get; set; }
    public int? MenuId { get; set; }
    public string? OrderType { get; set; }
    public List<SalesDetailReportDto> Reports { get; set; } = new List<SalesDetailReportDto>();
}