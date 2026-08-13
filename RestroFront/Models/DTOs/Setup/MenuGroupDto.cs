public class MenuGroupDto
{
    public int MenuHeaderId { get; set; }
    public string Title { get; set; } = "";
    public List<MenuDto> Items { get; set; } = new();
}
