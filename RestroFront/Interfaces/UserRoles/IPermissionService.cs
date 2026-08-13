using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface IPermissionService
{
    Task<PagedResult<PermissionDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<PermissionDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(PermissionDto model);

    Task<bool> UpdateAsync(PermissionDto model);

    Task<bool> DeleteAsync(int id);
}
