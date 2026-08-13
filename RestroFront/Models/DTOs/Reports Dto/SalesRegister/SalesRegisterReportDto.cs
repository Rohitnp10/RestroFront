using System;
using System.Collections.Generic;
using System.Text;

public class SalesRegisterReportDto
{
    public int BillId { get; set; }

    public string BillNo { get; set; } = string.Empty;

    public DateTime BillDate { get; set; }

    public string OutletName { get; set; } = string.Empty;

    public string TableName { get; set; } = string.Empty;

    public string OrderType { get; set; } = string.Empty;

    public string? CustomerName { get; set; }

    public string? ContactNo { get; set; }

    public decimal SubTotalAmount { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TaxableAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public bool IsIrdSynced { get; set; }

    public string PaymentModes { get; set; } = string.Empty;
}

public class SalesRegisterReportViewModel
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public int BranchId { get; set; }
    public int? OutletId { get; set; }
    public string? UserId { get; set; }
    public List<SalesRegisterReportDto> Reports { get; set; } = new List<SalesRegisterReportDto>();
}