using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Setup;

namespace RestroFront.Interfaces.Setup;

public interface IMenuAddonMappingService
{
    Task<PagedResult<MenuAddonMappingDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<List<MenuAddonMappingDto>?> GetByMenuIdAsync(int menuId);
    Task<List<MenuAddonDto>?> GetAddonsByMenuIdAsync(int menuId);
    Task<MenuAddonMappingDto?> GetByIdAsync(int id);
    Task<MenuAddonMappingDto?> GetByMenuAddonIdAsync(int id);

    Task<bool> CreateAsync(MenuAddonMappingDto model);
    Task<int> CreateBulkAsync(IEnumerable<MenuAddonMappingDto> models);
    Task<int> UpdateBulkAsync(IEnumerable<MenuAddonMappingDto> models);
    Task<int> DeleteBulkAsync(IEnumerable<MenuAddonMappingDto> models);
    Task<bool> UpdateAsync(MenuAddonMappingDto model);

    Task<bool> DeleteAsync(int id);
}
