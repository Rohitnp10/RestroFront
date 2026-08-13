using RestroFront.Models.DTOs.Common;


public class OutletDto : BaseEntityDto
{
    public int OutletId { get; set; }
    public string Name { get; set; } = null!;
    public string? Location { get; set; } = null;
    public string? PhoneNumber { get; set; }
    public string? UserId { get; set; }
    public string? Mode { get; set; }
}
