using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Setup;

namespace RestroFront.Interfaces.Setup;

public interface IMenuToppingMappingService
{
    Task<PagedResult<MenuToppingMappingDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<List<MenuToppingMappingDto>?> GetByMenuIdAsync(int menuId);
    Task<List<MenuToppingDto>?> GetToppingsByMenuandVariationIdAsync(int MenuId, int VariationId);
    Task<MenuToppingMappingDto?> GetByIdAsync(int id);
    Task<MenuToppingMappingDto?> GetByMenuToppingIdAsync(int id);

    Task<bool> CreateAsync(MenuToppingMappingDto model);
    Task<int> CreateBulkAsync(IEnumerable<MenuToppingMappingDto> models);
    Task<int> UpdateBulkAsync(IEnumerable<MenuToppingMappingDto> models);
    Task<int> DeleteBulkAsync(IEnumerable<MenuToppingMappingDto> models);
    Task<bool> UpdateAsync(MenuToppingMappingDto model);

    Task<bool> DeleteAsync(int id);

    Task<List<MenuToppingMappingDto>?> GetMenuToppingMappingByMenuId(int menuId);
}
