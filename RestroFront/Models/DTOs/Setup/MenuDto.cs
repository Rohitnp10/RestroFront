using RestroFront.Models.DTOs.Common;
using System.ComponentModel.DataAnnotations;


public class MenuDto :BaseEntityDto
{
    public int MenuId { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; } = 0;
    public string? ImagePath { get; set; }
    public int? SortOrder { get; set; }
    public bool IsPopular { get; set; } = false;
    public bool IsFree { get; set; } = false;

    // Foreign Key
    [Required(ErrorMessage = "Menu Header is required.")]
    public int MenuHeaderId { get; set; }

    // Foreign Key
    [Required(ErrorMessage = "Token Type is required.")]
    public int TokenTypeId { get; set; }
    public List<MenuVariationDto>? MenuVariations { get; set; } = new List<MenuVariationDto>();

    public string? UserId { get; set; }
    public string? Mode { get; set; }

}
