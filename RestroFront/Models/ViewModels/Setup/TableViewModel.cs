using System.ComponentModel.DataAnnotations;


public class TableViewModel
{
    public int TableId { get; set; }
    public string Name { get; set; } = null!; // Table name or Table Code
    public int Capacity { get; set; }
    public bool IsOccupied { get; set; } = false;
    public string Remarks { get; set; } = null!;

    // Foreign Key
    [Required(ErrorMessage = "Outlet is required.")]
    public int OutletId { get; set; }
}
