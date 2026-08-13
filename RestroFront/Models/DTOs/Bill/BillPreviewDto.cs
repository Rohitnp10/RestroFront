
public class BillPreviewDto
{
    public int OrderId { get; set; }
    public string? OrderNo { get; set; }
    public string? TableName { get; set; }
    public string? OutletName { get; set; }
    public string? CompanyName { get; set; }
    public string? CompanyAddress { get; set; }
    public string? CompanyContact { get; set; }
    public string? CompanyPanNo { get; set; }
    public string TransDate { get; set; } = DateTime.Now.ToString("dd-MMM-yyyy HH:mm");

    public List<BillPreviewItemDto> Items { get; set; } = new();

    public decimal SubTotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Taxable { get; set; }
    public decimal Vat { get; set; }
    public decimal Total { get; set; }
}

public class BillPreviewItemDto
{
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal Rate { get; set; }
    public decimal Amount { get; set; }

    public List<string> Variations { get; set; } = new();
    public List<string> Addons { get; set; } = new();
    public List<string> Toppings { get; set; } = new();
}