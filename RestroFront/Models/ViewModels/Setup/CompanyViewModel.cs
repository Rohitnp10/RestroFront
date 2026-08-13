using System.ComponentModel.DataAnnotations;


public class CompanyViewModel
{
    public int CompanyId { get; set; }
    public string Name { get; set; } = null!;
    public string ContactNo { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string? Images { get; set; }
    public decimal Coordinates { get; set; }
    public string Description { get; set; } = null!;
}
