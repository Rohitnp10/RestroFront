public class MenuToppingMappingRequestDto
{
    public List<MenuToppingMappingDto> MenuToppingMappings { get; set; }
        = new();

    public List<int> CurrentMenuToppingMappingIds { get; set; }
        = new();
}