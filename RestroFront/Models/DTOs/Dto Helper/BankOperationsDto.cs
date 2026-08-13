public class BankOperationsDto
{
    public IEnumerable<BankDto> BankDtos { get; set; } = new List<BankDto>();
    public BankDto? BankDto { get; set; }
}
