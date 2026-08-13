using Microsoft.AspNetCore.Identity;
using RestaurantManagementSystem.Domain.Entities.UserRoles.RolePermission;
using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Security;

namespace RestroFront.Interfaces.Setup;

public interface IRolePermissionService
{
    Task<PagedResult<RolePermissionDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<RolePermissionDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(RolePermissionDto model);

    Task<bool> UpdateAsync(RolePermissionDto model);

    Task<bool> DeleteAsync(int id);

    Task<List<PermissionDto>> GetAllPermissionsAsync();

    Task<List<int>> GetByRoleAsync(int roleId);

    Task<bool> AssignAsync(AssignRolePermissionDto model);
    Task<List<IdentityRole>> GetRolesAsync();
    Task<IdentityRole?> GetRoleByIdAsync(string id);
    Task<IdentityRole?> GetRoleByNameAsync(string roleName);
    Task<string?> GetRoleIdByUserIdAsync(string userId);

}
