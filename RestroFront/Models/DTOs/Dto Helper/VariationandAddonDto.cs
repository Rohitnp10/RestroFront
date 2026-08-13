
public class VariationandAddonDto
{
    public List<MenuVariationDto> Variations { get; set; } = new List<MenuVariationDto>();
    public List<MenuAddonDto> Addons { get; set; } = new List<MenuAddonDto>();
    public List<MenuAddonDto>? Toppings { get; set; } = new List<MenuAddonDto>();
}
