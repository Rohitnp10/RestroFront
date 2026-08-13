using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.Setup;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class MenuToppingMappingService : IMenuToppingMappingService
{
    private readonly IApiClient _apiClient;

    public MenuToppingMappingService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<MenuToppingMappingDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<MenuToppingMappingDto>>>(
                $"MenuToppingMappings/GetMenuToppingMappings?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<MenuToppingMappingDto>();
    }


    public async Task<List<MenuToppingMappingDto>?> GetByMenuIdAsync(int menuId)
    {
        var response = await _apiClient.GetAsync<ApiResponse<List<MenuToppingMappingDto>>>(
      $"MenuToppingMappings/GetAddonsListByMenuId?MenuId={menuId}");

        return response.Data ?? new List<MenuToppingMappingDto>();
    }

    public async Task<List<MenuToppingMappingDto>?> GetMenuToppingMappingByMenuId(int menuId)
    {
        var response = await _apiClient.GetAsync<ApiResponse<List<MenuToppingMappingDto>>>(
      $"MenuToppingMappings/GetMenuToppingMappingByMenuId?MenuId={menuId}");

        return response.Data ?? new List<MenuToppingMappingDto>();
    }

    public async Task<List<MenuToppingDto>?> GetToppingsByMenuandVariationIdAsync(int MenuId, int VariationId)
    {
        var response = await _apiClient.GetAsync<ApiResponse<List<MenuToppingDto>>>(
      $"MenuToppings/GetToppingsListByMenuandVariationId?MenuId={MenuId}&VariationId={VariationId}");

        return response.Data ?? new List<MenuToppingDto>();
    }



    public async Task<MenuToppingMappingDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<MenuToppingMappingDto>>(
                $"MenuToppingMappings/{id}");

        return response.Data;
    }

    public async Task<MenuToppingMappingDto?> GetByMenuAddonIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<MenuToppingMappingDto>>(
                $"MenuToppingMappings/GetMenuToppingMappingByAddonId?MenuAddonId={id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(MenuToppingMappingDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuToppingMappings/CreateMenuToppingMapping",
                model);

        return response.Success;
    }

    public async Task<int> CreateBulkAsync(IEnumerable<MenuToppingMappingDto> models)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuToppingMappings/CreateBulkMenuToppingMapping", models);

        return response.Data;
    }

    public async Task<bool> UpdateAsync(MenuToppingMappingDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuToppingMappings/UpdateMenuToppingMapping",
                model);

        return response.Success;
    }

    public async Task<int> UpdateBulkAsync(IEnumerable<MenuToppingMappingDto> models)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuToppingMappings/UpdateBulkMenuToppingMapping", models);

        return response.Data;
    }

    public async Task<int> DeleteBulkAsync(IEnumerable<MenuToppingMappingDto> models)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuToppingMappings/DeleteBulkMenuToppingMapping", models);

        return response.Data;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"MenuToppingMappings/DeleteMenuToppingMapping?MenuToppingMappingId={id}",
                new { });

        return response.Success;
    }


    public async Task<MenuToppingMappingDto?> GetByMenuToppingIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<MenuToppingMappingDto>>(
                $"MenuToppingMappings/GetMenuToppingMappingByToppingId?MenuToppingId={id}");

        return response.Data;
    }
}