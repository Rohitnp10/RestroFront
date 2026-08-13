using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface IMenuVariationService
{
    Task<PagedResult<MenuVariationDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<MenuVariationDto?> GetByIdAsync(int id);
    Task<List<MenuVariationDto>?> GetByMenuIdAsync(int menuId);
    Task<bool> CreateAsync(MenuVariationDto model);
    Task<bool> CreateBulkAsync(List<MenuVariationDto> dto);
    Task<bool> UpdateBulkAsync(List<MenuVariationDto> dto);

    Task<bool> UpdateAsync(MenuVariationDto model);

    Task<bool> DeleteAsync(int id);
}
