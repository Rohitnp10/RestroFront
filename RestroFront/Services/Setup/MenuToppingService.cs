using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.Setup;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class MenuToppingService : IMenuToppingService
{
    private readonly IApiClient _apiClient;

    public MenuToppingService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<MenuToppingDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<MenuToppingDto>>>(
                $"MenuToppings/GetMenuToppings?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<MenuToppingDto>();
    }


    public async Task<List<MenuToppingDto>?> GetByMenuIdAsync(int menuId)
    {
        var response = await _apiClient.GetAsync<ApiResponse<List<MenuToppingDto>>>(
      $"MenuToppings/GetAddonsListByMenuId?MenuId={menuId}");

        return response.Data ?? new List<MenuToppingDto>();
    }



    public async Task<MenuToppingDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<MenuToppingDto>>(
                $"MenuToppings/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(MenuToppingDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuToppings/CreateMenuTopping",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(MenuToppingDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "MenuToppings/UpdateMenuTopping",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"MenuToppings/DeleteMenuTopping?MenuToppingId={id}",
                new { });

        return response.Success;
    }
}