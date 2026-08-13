public class DebtorOperationsDto
{
    public IEnumerable<DebtorDto> DebtorDtos { get; set; } = new List<DebtorDto>();
    public IEnumerable<DebtorBalanceDto> DebtorBalanceDto { get; set; } = new List<DebtorBalanceDto>();
    public DebtorDto? DebtorDto { get; set; }
}
