namespace RestroFront.Models.DTOs.Setup;

public class SystemMenuDto
{
    public int SystemMenuId { get; set; }
    public string Key { get; set; } = null!;
    public string Value { get; set; } = null!;
    public string? Description { get; set; } = null!;
}
