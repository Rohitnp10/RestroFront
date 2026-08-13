
public class SystemSubMenuDto 
{
    public int SystemSubMenuId { get; set; }
    public int SystemMenuId { get; set; }
    public string Name { get; set; } = null!;
    public string RouteUrl { get; set; } = null!;
    public string? Icon { get; set; } = null!;
    public string? Description { get; set; }
    public string? Remarks { get; set; }
}
