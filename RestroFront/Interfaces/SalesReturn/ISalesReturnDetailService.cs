using RestaurantManagementSystem.Domain.Entities.SalesReturn;
using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface ISalesReturnDetailService
{
    Task<PagedResult<SalesReturnDetailDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<SalesReturnDetailDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(SalesReturnDetailDto model);

    Task<bool> UpdateAsync(SalesReturnDetailDto model);

    Task<bool> DeleteAsync(int id);
}
