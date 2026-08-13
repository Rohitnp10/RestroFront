public class OpeningBalanceOperationsDto
{
    public IEnumerable<OpeningBalanceDto> OpeningBalance { get; set; } = new List<OpeningBalanceDto>();
    public OpeningBalanceDto? OpeningBalanceDto { get; set; }
}
