using RestroFront.Models.Enums;


public class OrdersFilterDto
{
    public int OrdersId { get; set; }
    public string OrderNo { get; set; }
    public DateTime OrdersDate { get; set; }
    public decimal OrdersTotalAmount { get; set; }
    public string TableName { get; set; }
    public string CreatedBy { get; set; }
    public OrderType OrderType { get; set; }
    public OrderStatus Status { get; set; }

    public decimal ProcessingQty { get; set; }
    public decimal ServedQty { get; set; }
    public decimal CancelledQty { get; set; }
    public decimal ComplimentaryQty { get; set; }
}
