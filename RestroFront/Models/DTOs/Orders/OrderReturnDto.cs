namespace RestroFront.Models.DTOs.Orders;

public class OrderReturnDto
{
    public int OrderReturnId { get; set; }
    public int OrdersId { get; set; }
    public int OrdersDetailId { get; set; }
    public int Quantity { get; set; }
    public string Reason { get; set; } = string.Empty;

    public string? Mode { get; set; }
    public string? UserId { get; set; }
}
