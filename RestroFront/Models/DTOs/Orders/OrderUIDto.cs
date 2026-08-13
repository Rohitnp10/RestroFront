using RestroFront.Models.DTOs.Setup;

namespace RestroFront.Models.DTOs.Orders;

public class MenuOrderUiDto
{
    public List<MenuHeaderNode> Headers { get; set; } = new();
}

public class MenuHeaderNode
{
    public int MenuHeaderId { get; set; }
    public string Title { get; set; }

    public List<MenuNode> Menus { get; set; } = new();
}

public class MenuNode
{
    public int MenuId { get; set; }
    public int MenuHeaderId { get; set; }
    public string Name { get; set; }
    public string? ImagePath { get; set; }
    public decimal Price { get; set; }

    public List<MenuVariationDto> Variations { get; set; } = new();
    public List<MenuAddonDto> Addons { get; set; } = new();
}
