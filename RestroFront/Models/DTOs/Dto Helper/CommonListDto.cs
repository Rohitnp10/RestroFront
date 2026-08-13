
public class CommonListDto
{
    public MenuHeaderDto? menuHeaderDto { get; set; } = new();
    public MenuDto? menuDto { get; set; } = new();
    public List<MenuVariationDto>? menuVariationDtos { get; set; } = new();
}
