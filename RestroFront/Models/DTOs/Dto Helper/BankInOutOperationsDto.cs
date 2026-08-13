public class BankInOutOperationsDto
{
    public IEnumerable<BankInOutDto> BankInOutDtos { get; set; } = new List<BankInOutDto>();
    public BankInOutDto? BankInOutDto { get; set; }
}
