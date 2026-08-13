using System;
using System.Collections.Generic;
using System.Text;


public class ItemCancellationReportDto
{
    public int OrdersId { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }

    public string OutletName { get; set; } = string.Empty;
    public string TableName { get; set; } = string.Empty;

    public string ItemName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LostAmount { get; set; }

    public string CancellationType { get; set; } = string.Empty;
    public string? CancellationRemarks { get; set; }

    public string? CancelledBy { get; set; }
    public DateTime? CancelledDate { get; set; }
}

public class ItemCancellationReportViewModel
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public int BranchId { get; set; }
    public int? OutletId { get; set; }
    public string? UserId { get; set; }
    public List<ItemCancellationReportDto> Reports { get; set; } = new List<ItemCancellationReportDto>();
}