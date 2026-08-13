using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Setup;

namespace RestroFront.Interfaces.Setup;

public interface IOutletService
{
    Task<PagedResult<OutletDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<OutletDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(OutletDto model);

    Task<bool> UpdateAsync(OutletDto model);

    Task<bool> DeleteAsync(int id);
}
