using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class MenuHeaderService : IMenuHeaderService
{
    private readonly IApiClient _apiClient;

    public MenuHeaderService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<MenuHeaderDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<MenuHeaderDto>>>(
                $"MenuHeaders/GetMenuHeaders?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<MenuHeaderDto>();
    }

    public async Task<MenuHeaderDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<MenuHeaderDto>>(
                $"MenuHeaders/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(MenuHeaderDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuHeaders/CreateMenuHeader",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(MenuHeaderDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuHeaders/UpdateMenuHeader",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"MenuHeaders/DeleteMenuHeader?MenuHeaderId={id}",
                new { });

        return response.Success;
    }
}