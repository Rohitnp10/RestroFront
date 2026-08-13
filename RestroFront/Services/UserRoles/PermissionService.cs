using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class PermissionService : IPermissionService
{
    private readonly IApiClient _apiClient;

    public PermissionService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<PermissionDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<PermissionDto>>>(
                $"Permissions/GetPermissions?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<PermissionDto>();
    }

    public async Task<PermissionDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PermissionDto>>(
                $"Permissions/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(PermissionDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Permissions/CreatePermission",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(PermissionDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Permissions/UpdatePermission",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"Permissions/DeletePermission?PermissionId={id}",
                new { });

        return response.Success;
    }
}