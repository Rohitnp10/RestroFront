using RestaurantManagementSystem.Application.DTOs.Printer;
using RestaurantManagementSystem.Application.DTOs.Printing;
using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface IPrinterService
{
    Task<PagedResult<PrinterDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<PrinterDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(PrinterDto model);

    Task<bool> UpdateAsync(PrinterDto model);

    Task<bool> DeleteAsync(int id);
    Task<List<PrinterStatusDto>> getPrinterStatus();
}
