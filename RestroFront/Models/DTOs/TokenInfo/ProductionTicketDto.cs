

public class ProductionTicketDto
{
    public int TokenTypeId { get; set; }

    public string TokenTypeName { get; set; } = string.Empty;

    public List<ProductionTicketItemDto> Items { get; set; } = new();
}
