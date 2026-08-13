using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Setup;


public interface ISystemMenuService
{
    Task<PagedResult<SystemMenuDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<SystemMenuDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(SystemMenuDto model);

    Task<bool> UpdateAsync(SystemMenuDto model);

    Task<bool> DeleteAsync(int id);
}
