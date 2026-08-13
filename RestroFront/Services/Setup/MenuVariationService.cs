using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class MenuVariationService : IMenuVariationService
{
    private readonly IApiClient _apiClient;

    public MenuVariationService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<MenuVariationDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<MenuVariationDto>>>(
                $"MenuVariations/GetMenuVariations?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<MenuVariationDto>();
    }


    public async Task<List<MenuVariationDto>?> GetByMenuIdAsync(int menuId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<List<MenuVariationDto>>>(
                $"MenuVariations/GetMenuVariationByMenuId?MenuId={menuId}");

        return response.Data ?? new List<MenuVariationDto>();
    }

    public async Task<MenuVariationDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<MenuVariationDto>>(
                $"MenuVariations/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(MenuVariationDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuVariations/CreateMenuVariation",
                model);

        return response.Success;
    }

    public async Task<bool> CreateBulkAsync(List<MenuVariationDto> dto)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuVariations/CreateBulkMenuVariation",
                dto);

        return response.Success;
    }

    public async Task<bool> UpdateBulkAsync(List<MenuVariationDto> dto)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuVariations/UpdateBulkMenuVariation",
                dto);

        return response.Success;
    }


    public async Task<bool> UpdateAsync(MenuVariationDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuVariations/UpdateMenuVariation",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"MenuVariations/DeleteMenuVariation?MenuVariationId={id}",
                new { });

        return response.Success;
    }
}