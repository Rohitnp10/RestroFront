using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Setup;

namespace RestroFront.Interfaces.Setup;

public interface IMenuAddonService
{
    Task<PagedResult<MenuAddonDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<List<MenuAddonDto>?> GetByMenuIdAsync(int menuId);
    Task<MenuAddonDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(MenuAddonDto model);

    Task<bool> UpdateAsync(MenuAddonDto model);

    Task<bool> DeleteAsync(int id);
}
