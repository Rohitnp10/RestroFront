using RestroFront.Models.DTOs.Common;


public class CompanyDto : BaseEntityDto
{
    public int CompanyId { get; set; }
    public string Name { get; set; } = null!;
    public string ContactNo { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string? PanNo { get; set; } = null!;
    public string? Email { get; set; } = null!;
    public string? Images { get; set; }
    public decimal? LatitiudeCoordinates { get; set; }
    public decimal? LongitudeCoordinates { get; set; }
    public string? Description { get; set; } = null!;
}
