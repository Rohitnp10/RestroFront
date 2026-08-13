public class UpdateOrderDiscountDto
{
    public int OrderId { get; set; }

    public decimal SubTotalAmount { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TaxableAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal GrandTotalAmount { get; set; }
}