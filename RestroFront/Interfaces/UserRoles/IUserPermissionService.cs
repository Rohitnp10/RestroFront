using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface IUserPermissionService
{
    Task<PagedResult<UserPermissionDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<UserPermissionDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(UserPermissionDto model);

    Task<bool> UpdateAsync(UserPermissionDto model);

    Task<bool> DeleteAsync(int id);

    Task<UserPermissionAssignmentResultDto> GetAssignedAsync(string userId, string roleId);
    Task<bool> AssignAsync(AssignUserPermissionDto dto);
}
