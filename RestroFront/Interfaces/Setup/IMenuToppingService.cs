using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Setup;

namespace RestroFront.Interfaces.Setup;

public interface IMenuToppingService
{
    Task<PagedResult<MenuToppingDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<List<MenuToppingDto>?> GetByMenuIdAsync(int menuId);
    Task<MenuToppingDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(MenuToppingDto model);

    Task<bool> UpdateAsync(MenuToppingDto model);

    Task<bool> DeleteAsync(int id);
}
