using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.Setup;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class MenuAddonService : IMenuAddonService
{
    private readonly IApiClient _apiClient;

    public MenuAddonService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<MenuAddonDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<MenuAddonDto>>>(
                $"MenuAddons/GetMenuAddons?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<MenuAddonDto>();
    }


    public async Task<List<MenuAddonDto>?> GetByMenuIdAsync(int menuId)
    {
        var response = await _apiClient.GetAsync<ApiResponse<List<MenuAddonDto>>>(
      $"MenuAddons/GetAddonsListByMenuId?MenuId={menuId}");

        return response.Data ?? new List<MenuAddonDto>();
    }



    public async Task<MenuAddonDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<MenuAddonDto>>(
                $"MenuAddons/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(MenuAddonDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuAddons/CreateMenuAddon",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(MenuAddonDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuAddons/UpdateMenuAddon",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"MenuAddons/DeleteMenuAddon?MenuAddonId={id}",
                new { });

        return response.Success;
    }
}