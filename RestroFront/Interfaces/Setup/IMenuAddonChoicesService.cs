using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Setup;

namespace RestroFront.Interfaces.Setup;

public interface IMenuAddonChoicesService
{
    Task<PagedResult<MenuAddonChoicesDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<MenuAddonChoicesDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(MenuAddonChoicesDto model);

    Task<bool> UpdateAsync(MenuAddonChoicesDto model);

    Task<bool> DeleteAsync(int id);
}
