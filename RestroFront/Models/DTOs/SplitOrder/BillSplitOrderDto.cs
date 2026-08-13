using RestroFront.Models.DTOs.Bill;

public class BillSplitOrderDto
{
    public int ParentOrderId { get; set; }
    public int? TableId { get; set; }
    public BillDto Bill { get; set; } = new();
    public List<BillSplitOrderItemDto> Items { get; set; } = new();
}

public class BillSplitOrderItemDto
{
    public int OrdersDetailId { get; set; }

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}