using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.Setup;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class MenuAddonMappingService : IMenuAddonMappingService
{
    private readonly IApiClient _apiClient;

    public MenuAddonMappingService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<MenuAddonMappingDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<MenuAddonMappingDto>>>(
                $"MenuAddonMappings/GetMenuAddonMappings?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<MenuAddonMappingDto>();
    }


    public async Task<List<MenuAddonMappingDto>?> GetByMenuIdAsync(int menuId)
    {
        var response = await _apiClient.GetAsync<ApiResponse<List<MenuAddonMappingDto>>>(
      $"MenuAddonMappings/GetAddonsListByMenuId?MenuId={menuId}");

        return response.Data ?? new List<MenuAddonMappingDto>();
    }

    public async Task<List<MenuAddonDto>?> GetAddonsByMenuIdAsync(int menuId)
    {
        var response = await _apiClient.GetAsync<ApiResponse<List<MenuAddonDto>>>(
      $"MenuAddons/GetAddonsListByMenuId?MenuId={menuId}");

        return response.Data ?? new List<MenuAddonDto>();
    }



    public async Task<MenuAddonMappingDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<MenuAddonMappingDto>>(
                $"MenuAddonMappings/{id}");

        return response.Data;
    }

    public async Task<MenuAddonMappingDto?> GetByMenuAddonIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<MenuAddonMappingDto>>(
                $"MenuAddonMappings/GetMenuAddonMappingByAddonId?MenuAddonId={id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(MenuAddonMappingDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuAddonMappings/CreateMenuAddonMapping",
                model);

        return response.Success;
    }

    public async Task<int> CreateBulkAsync(IEnumerable<MenuAddonMappingDto> models)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuAddonMappings/CreateBulkMenuAddonMapping", models);

        return response.Data;
    }

    public async Task<bool> UpdateAsync(MenuAddonMappingDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuAddonMappings/UpdateMenuAddonMapping",
                model);

        return response.Success;
    }

    public async Task<int> UpdateBulkAsync(IEnumerable<MenuAddonMappingDto> models)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuAddonMappings/UpdateBulkMenuAddonMapping", models);

        return response.Data;
    }


    public async Task<int> DeleteBulkAsync(IEnumerable<MenuAddonMappingDto> models)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuAddonMappings/DeleteBulkMenuAddonMapping", models);

        return response.Data;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"MenuAddonMappings/DeleteMenuAddonMapping?MenuAddonMappingId={id}",
                new { });

        return response.Success;
    }
}