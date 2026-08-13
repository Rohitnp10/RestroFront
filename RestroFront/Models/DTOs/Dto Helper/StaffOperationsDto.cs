
public class StaffOperationsDto
{
    public StaffDto StaffDto { get; set; } = new();
    public IEnumerable<StaffDto> StaffDtos { get; set; } = new List<StaffDto>();
}