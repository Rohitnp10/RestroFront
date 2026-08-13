using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Setup;


public interface ISystemSubMenuService
{
    Task<PagedResult<SystemSubMenuDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<SystemSubMenuDto?> GetByIdAsync(int id);
    Task<List<SystemSubMenuDto>?> GetSubSytemListBySystemMenuId(int SystemMenuId);

    Task<bool> CreateAsync(SystemSubMenuDto model);

    Task<bool> UpdateAsync(SystemSubMenuDto model);

    Task<bool> DeleteAsync(int id);
}
