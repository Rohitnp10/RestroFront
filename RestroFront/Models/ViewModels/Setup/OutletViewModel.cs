using System.ComponentModel.DataAnnotations;


public class OutletViewModel
{
    public int OutletId { get; set; }
    public string Name { get; set; } = null!;
    public string? Location { get; set; } = null;
    public string? PhoneNumber { get; set; }
}
