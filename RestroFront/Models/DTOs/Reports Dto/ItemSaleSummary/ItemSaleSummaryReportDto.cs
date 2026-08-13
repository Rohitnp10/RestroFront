using System;
using System.Collections.Generic;
using System.Text;


public class ItemSaleSummaryReportDto
{
    public int MenuId { get; set; }
    public string ItemName { get; set; }
    public string Category { get; set; }
    public int QtySold { get; set; }
    public decimal Revenue { get; set; }
    public decimal AverageRate { get; set; }

}

public class ItemSaleSummaryReportViewModel
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public int BranchId { get; set; }
    public int? MenuHeaderId { get; set; }
    public int? OutletId { get; set; }
    public string? UserId { get; set; }
    public List<ItemSaleSummaryReportDto> Reports { get; set; } = new List<ItemSaleSummaryReportDto>();
}