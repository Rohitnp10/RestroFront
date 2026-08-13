using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class UserPermissionService : IUserPermissionService
{
    private readonly IApiClient _apiClient;

    public UserPermissionService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<UserPermissionDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<UserPermissionDto>>>(
                $"UserPermissions/GetUserPermissions?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<UserPermissionDto>();
    }

    public async Task<UserPermissionDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<UserPermissionDto>>(
                $"UserPermissions/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(UserPermissionDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "UserPermissions/CreateUserPermission",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(UserPermissionDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "UserPermissions/UpdateUserPermission",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"UserPermissions/DeleteUserPermission?UserPermissionId={id}",
                new { });

        return response.Success;
    }

    public async Task<UserPermissionAssignmentResultDto> GetAssignedAsync(
        string userId,
        string roleId)
    {
        var response =
            await _apiClient.GetAsync<ApiResponse<UserPermissionAssignmentResultDto>>(
                $"UserPermissions/GetAssigned?userId={userId}&roleId={roleId}");

        return response.Data ?? new UserPermissionAssignmentResultDto();
    }

    public async Task<bool> AssignAsync(
        AssignUserPermissionDto dto)
    {
        var response =
            await _apiClient.PostAsync<ApiResponse<string>>(
                "UserPermissions/Assign",
                dto);

        return response.Success;
    }

}