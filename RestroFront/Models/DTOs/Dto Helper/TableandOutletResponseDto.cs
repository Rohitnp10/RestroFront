public class TableandOutletResponseDto
{
    public IEnumerable<TableDto> Tables { get; set; } = new List<TableDto>();
    public IEnumerable<OutletDto> Outlets { get; set; } = new List<OutletDto>();
    public TableDto? TablesDto { get; set; }
    public OutletDto? OutletsDto { get; set; }
}
