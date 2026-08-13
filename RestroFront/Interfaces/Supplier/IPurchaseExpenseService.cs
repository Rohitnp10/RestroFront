using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface IPurchaseExpenseService
{
    Task<PagedResult<PurchaseExpenseDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<PurchaseExpenseDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(PurchaseExpenseDto model);

    Task<bool> UpdateAsync(PurchaseExpenseDto model);

    Task<bool> DeleteAsync(int id);

    Task<PagedResult<PurchaseExpenseDto>> GetAllAsync(
       DateOnly? fromDate = null,
       DateOnly? toDate = null,
        int? SupplierId = null,
       string? userId = null);
}
