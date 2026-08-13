public class MenuAddonMappingRequestDto
{
    public List<MenuAddonMappingDto> MenuAddonMappings { get; set; }
        = new();

    public List<int> CurrentMenuAddonMappingIds { get; set; }
        = new();
}