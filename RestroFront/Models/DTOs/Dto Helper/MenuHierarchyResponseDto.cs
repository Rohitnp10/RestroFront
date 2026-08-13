using RestroFront.Models.DTOs.Setup;


public class MenuHierarchyResponseDto
{
    public List<MenuHeaderDto> MenuHeaderDtos { get; set; } = new List<MenuHeaderDto>();
    public List<MenuDto> MenuDtos { get; set; } = new List<MenuDto>();
    public List<MenuVariationDto> MenuVariationDtos { get; set; } = new List<MenuVariationDto>();
    public List<MenuAddonDto> MenuAddonDtos { get; set; } = new List<MenuAddonDto>();

    public MenuHeaderViewModel? MenuHeaderViewModel { get; set; } = new();
    public MenuAddonDto? MenuAddonDto { get; set; } = new();
    public MenuToppingDto? MenuToppingDto { get; set; } = new();
    public TokenTypeDto? TokenTypeDto { get; set; } = new();
}
