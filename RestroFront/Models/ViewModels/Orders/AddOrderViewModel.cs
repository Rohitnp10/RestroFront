
using RestroFront.Models.DTOs.Orders;

public class AddOrderViewModel
{
    public IEnumerable<MenuHeaderDto>? MenuHeader { get; set; } = new List<MenuHeaderDto>();
    public IEnumerable<MenuDto>? Menu { get; set; } = new List<MenuDto>();
    public ILookup<int, MenuDto>? MenuGrouped { get; set; }
    public ILookup<int, MenuHeaderDto>? MenuHeaderGrouped { get; set; }
    public OrderandOrderDetailResponseDto? ordersDtos { get; set; } = new();
    public List<MenuVariationDto>? Variations { get; set; } = new();
    public List<MenuAddonDto>? Addons { get; set; } = new();

    public MenuOrderUiDto MenuTree { get; set; } = new();

}
