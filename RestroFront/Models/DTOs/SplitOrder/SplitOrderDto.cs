public class SplitOrderDto
{
    public int ParentOrderId { get; set; }

    public int TableId { get; set; }

    public List<SplitOrderItemDto> Items { get; set; } = new();
}

public class SplitOrderItemDto
{
    public int OrdersDetailId { get; set; }

    public int Quantity { get; set; }
}