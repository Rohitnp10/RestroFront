using RestaurantManagementSystem.Application.DTOs.Printer;

public class PrinterOperationsDto
{
    public IEnumerable<PrinterDto> PrinterDtos { get; set; } = new List<PrinterDto>();
    public PrinterDto? PrinterDto { get; set; }
}
