using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface IMenuHeaderService
{
    Task<PagedResult<MenuHeaderDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<MenuHeaderDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(MenuHeaderDto model);

    Task<bool> UpdateAsync(MenuHeaderDto model);

    Task<bool> DeleteAsync(int id);
}
