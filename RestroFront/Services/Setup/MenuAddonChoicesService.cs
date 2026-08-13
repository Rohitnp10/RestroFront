using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.Setup;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class MenuAddonChoicesService : IMenuAddonChoicesService
{
    private readonly IApiClient _apiClient;

    public MenuAddonChoicesService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<MenuAddonChoicesDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<MenuAddonChoicesDto>>>(
                $"MenuAddonChoicess/GetMenuAddonChoicess?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<MenuAddonChoicesDto>();
    }

    public async Task<MenuAddonChoicesDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<MenuAddonChoicesDto>>(
                $"MenuAddonChoicess/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(MenuAddonChoicesDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuAddonChoicess/CreateMenuAddonChoices",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(MenuAddonChoicesDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuAddonChoicess/UpdateMenuAddonChoices",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"MenuAddonChoicess/DeleteMenuAddonChoices?MenuAddonChoicesId={id}",
                new { });

        return response.Success;
    }
}