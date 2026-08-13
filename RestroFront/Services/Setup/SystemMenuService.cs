using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.Setup;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class SystemMenuService : ISystemMenuService
{
    private readonly IApiClient _apiClient;

    public SystemMenuService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<SystemMenuDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<SystemMenuDto>>>(
                $"SystemMenus/GetSystemMenus?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<SystemMenuDto>();
    }

    public async Task<SystemMenuDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<SystemMenuDto>>(
                $"SystemMenus/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(SystemMenuDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "SystemMenus/CreateSystemMenu",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(SystemMenuDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "SystemMenus/UpdateSystemMenu",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"SystemMenus/DeleteSystemMenu?SystemMenuId={id}",
                new { });

        return response.Success;
    }
}