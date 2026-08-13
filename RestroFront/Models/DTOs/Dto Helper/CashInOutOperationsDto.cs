public class CashInOutOperationsDto
{
    public IEnumerable<CashInOutDto> CashInOutDtos { get; set; } = new List<CashInOutDto>();
    public CashInOutDto? CashInOutDto { get; set; }
}
