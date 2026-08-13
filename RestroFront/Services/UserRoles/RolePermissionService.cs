using Microsoft.AspNetCore.Identity;
using RestaurantManagementSystem.Domain.Entities.UserRoles.RolePermission;
using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.Security;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class RolePermissionService : IRolePermissionService
{
    private readonly IApiClient _apiClient;

    public RolePermissionService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<RolePermissionDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<RolePermissionDto>>>(
                $"RolePermissions/GetRolePermissions?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<RolePermissionDto>();
    }

    public async Task<RolePermissionDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<RolePermissionDto>>(
                $"RolePermissions/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(RolePermissionDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "RolePermissions/CreateRolePermission",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(RolePermissionDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "RolePermissions/UpdateRolePermission",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"RolePermissions/DeleteRolePermission?RolePermissionId={id}",
                new { });

        return response.Success;
    }


    public async Task<List<PermissionDto>> GetAllPermissionsAsync()
    {
        var response =
            await _apiClient.GetAsync<ApiResponse<List<PermissionDto>>>(
                "RolePermissions/GetAllPermissions");

        return response.Data ?? new List<PermissionDto>();
    }

    public async Task<List<int>> GetByRoleAsync(int roleId)
    {
        var response =
            await _apiClient.GetAsync<ApiResponse<List<int>>>(
                $"RolePermissions/GetByRole/{roleId}");

        return response.Data ?? new List<int>();
    }

    public async Task<bool> AssignAsync(AssignRolePermissionDto model)
    {
        var response =
            await _apiClient.PostAsync<ApiResponse<string>>(
                "RolePermissions/Assign",
                model);

        return response.Success;
    }

    public async Task<List<IdentityRole>> GetRolesAsync()
    {
        var response = await _apiClient
            .GetAsync<ApiResponse<IEnumerable<IdentityRole>>>(
                "RolePermissions/GetRoles");

        return response.Data?.ToList() ?? new List<IdentityRole>();
    }

    public async Task<IdentityRole?> GetRoleByIdAsync(string id)
    {
        var response = await _apiClient
            .GetAsync<ApiResponse<IdentityRole>>(
                $"RolePermissions/{id}");

        return response.Data;
    }

    public async Task<IdentityRole?> GetRoleByNameAsync(string roleName)
    {
        var response = await _apiClient
            .GetAsync<ApiResponse<IdentityRole>>(
                $"RolePermissions/name/{roleName}");

        return response.Data;
    }

    public async Task<string?> GetRoleIdByUserIdAsync(string userId)
    {
        var response = await _apiClient
            .GetAsync<ApiResponse<string?>>(
                $"RolePermissions/GetRoleIdByUserId/{userId}");

        return response.Data;
    }



}