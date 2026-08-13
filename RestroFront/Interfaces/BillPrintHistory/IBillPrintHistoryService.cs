using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface IBillPrintHistoryService
{
    Task<PagedResult<BillPrintHistoryDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<BillPrintHistoryDto?> GetByIdAsync(int id);
    Task<BillPrintHistoryDto?> GetLatestPrintAsync(int BillId);

    Task<bool> CreateAsync(BillPrintHistoryDto model);

    Task<bool> UpdateAsync(BillPrintHistoryDto model);

    Task<bool> DeleteAsync(int id);
}
