using RestroFront.Models.DTOs.Common;


public class TokenTypeDto : BaseEntityDto
{
    public int TokenTypeId { get; set; }
    public string Name { get; set; } = null!;
    public string Alias { get; set; } = null!;
    public string? Description { get; set; }
    public string? UserId { get; set; }
    public string? Mode { get; set; }
}
