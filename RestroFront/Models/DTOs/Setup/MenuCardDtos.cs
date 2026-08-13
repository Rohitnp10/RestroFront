namespace RestroFront.Models.DTOs.Setup.MenuCardDtos
{
    public class MenuCardResponseDto
    {
        public List<MenuHeaderCardDto> MenuHeaders { get; set; } = new();
    }

    public class MenuHeaderCardDto
    {
        public int MenuHeaderId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<MenuCardItemDto> Menus { get; set; } = new();
    }

    public class MenuCardItemDto
    {
        public int MenuId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? ImagePath { get; set; }
        public bool IsPopular { get; set; }
        public bool IsFree { get; set; }
        public int MenuHeaderId { get; set; }
        public List<MenuVariationCardDto> Variations { get; set; } = new();
        public List<MenuAddonCardDto> Addons { get; set; } = new();
    }

    public class MenuVariationCardDto
    {
        public int MenuVariationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsDefault { get; set; }
        public List<MenuToppingCardDto> Toppings { get; set; } = new();
    }

    public class MenuAddonCardDto
    {
        public int MenuAddonId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

    public class MenuToppingCardDto
    {
        public int MenuToppingId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}