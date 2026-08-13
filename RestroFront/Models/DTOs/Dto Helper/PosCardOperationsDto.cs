public class PosCardOperationsDto
{
    public IEnumerable<PosCardDto> PosCardDtos { get; set; } = new List<PosCardDto>();
    public PosCardDto? PosCardDto { get; set; }
}
