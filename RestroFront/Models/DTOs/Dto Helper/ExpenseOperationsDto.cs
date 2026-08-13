public class ExpenseOperationsDto
{
    public IEnumerable<ExpenseDto> ExpenseDtos { get; set; } = new List<ExpenseDto>();
    public ExpenseDto? ExpenseDto { get; set; }
}
