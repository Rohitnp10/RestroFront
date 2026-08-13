public class ComplimentaryCreateDto
{
    public int OrdersId { get; set; }

    public int OrdersDetailId { get; set; }

    public decimal Quantity { get; set; }

    public string? UserId { get; set; }
    public string? Mode { get; set; }
}