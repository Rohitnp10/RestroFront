public class SalesReportViewModel
{
    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public int? OrderStatus { get; set; }

    public string? BillingStatus { get; set; }

    public List<SalesReportDto> Reports { get; set; } = new();
}