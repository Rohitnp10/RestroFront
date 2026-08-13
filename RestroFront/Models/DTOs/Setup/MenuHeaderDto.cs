
using RestroFront.Models.DTOs.Common;

public class MenuHeaderDto : BaseEntityDto
{
    public int MenuHeaderId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }
    public string? UserId { get; set; }
    public string? Mode { get; set; }
}
