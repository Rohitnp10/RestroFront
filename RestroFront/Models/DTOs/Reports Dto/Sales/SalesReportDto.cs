
public class SalesReportDto
{
    public string Product { get; set; }

    public string Item { get; set; }

    public string Variation { get; set; }


    public decimal SubTotal { get; set; }

    public decimal Discount { get; set; }

    public decimal Tax { get; set; }

    public decimal Total { get; set; }


    public int SalesQty { get; set; }

    public int NetQty { get; set; }


    public int Delivered { get; set; }

    public int Confirmed { get; set; }

    public int Complimentary { get; set; }

    public int Returned { get; set; }

    public int Cancelled { get; set; }


    public string BillingStatus { get; set; }
}