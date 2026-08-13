namespace RestaurantManagementSystem.Application.Dtos.MenuFilter
{
    public class MenuFilterResultDto
    {
        public List<MenuFilterMenuDto> FilterMenus { get; set; } = new();
        public List<MenuFilterVariationDto> FilterMenuVariations { get; set; } = new();
        public List<MenuFilterAddonDto> FilterMenuAddons { get; set; } = new();
        public List<MenuFilterToppingDto> FilterMenuToppings { get; set; } = new();
    }

    public class MenuFilterMenuDto
    {
        public int MenuId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? ImagePath { get; set; }
        public int MenuHeaderId { get; set; }
        public int? TokenTypeId { get; set; }
    }

    public class MenuFilterVariationDto
    {
        public int MenuVariationId { get; set; }
        public int MenuId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsDefault { get; set; }
    }

    public class MenuFilterAddonDto
    {
        public int MenuId { get; set; }
        public int MenuAddonId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

    public class MenuFilterToppingDto
    {
        public int MenuId { get; set; }
        public int MenuVariationId { get; set; }
        public int MenuToppingId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}