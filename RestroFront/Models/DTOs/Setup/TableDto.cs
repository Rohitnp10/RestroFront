using RestroFront.Models.DTOs.Common;
using System.ComponentModel.DataAnnotations;


public class TableDto : BaseEntityDto
{
    public int TableId { get; set; }
    public string Name { get; set; } = null!; // Table name or Table Code
    public int Capacity { get; set; }
    public bool IsOccupied { get; set; } = false;
    public string Remarks { get; set; } = null!;
    public string? OutletName { get; set; } = null!;

    // Foreign Key
    [Required(ErrorMessage = "Outlet is required.")]
    public int OutletId { get; set; }

    public string? UserId { get; set; }
    public string? Mode { get; set; }
}
