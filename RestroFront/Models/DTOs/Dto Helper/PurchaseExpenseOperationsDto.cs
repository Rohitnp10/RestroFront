
public class PurchaseExpenseOperationsDto
{
    public IEnumerable<PurchaseExpenseDto> PurchaseExpenseDtos { get; set; } = new List<PurchaseExpenseDto>();
    public PurchaseExpenseDto? PurchaseExpenseDto { get; set; }

    public string? Search { get; set; }
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
    public string? UserId { get; set; }
    public int? SupplierId { get; set; }
}


