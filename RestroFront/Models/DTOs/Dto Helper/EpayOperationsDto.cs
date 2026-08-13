public class EpayOperationsDto
{
    public IEnumerable<EpayDto> EpayDtos { get; set; } = new List<EpayDto>();
    public EpayDto? EpayDto { get; set; }
}
