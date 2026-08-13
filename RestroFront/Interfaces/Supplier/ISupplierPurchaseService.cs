using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface ISupplierPurchaseService
{
    Task<PagedResult<SupplierPurchaseDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<SupplierPurchaseDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(SupplierPurchaseDto model);

    Task<bool> UpdateAsync(SupplierPurchaseDto model);

    Task<bool> DeleteAsync(int id);
}
