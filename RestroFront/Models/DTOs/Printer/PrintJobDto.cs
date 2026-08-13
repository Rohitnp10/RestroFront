namespace RestaurantManagementSystem.Application.DTOs.Printer;

public class PrintJobDto
{
    public long PrintJobId { get; set; }
    public int TokenTypeId { get; set; }
    public string TokenTypeName { get; set; } = "";
    public string Status { get; set; } = "";
    public bool IsReprint { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime? PrintedDate { get; set; }
}