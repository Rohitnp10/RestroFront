
public class ProductionTicketItemDto
{
    public int MenuId { get; set; }

    public string MenuName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal NetAmount { get; set; }

    public bool IsFree { get; set; }
}
