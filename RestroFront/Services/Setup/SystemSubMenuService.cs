using Microsoft.AspNetCore.Mvc.RazorPages;
using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.Setup;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class SystemSubMenuService : ISystemSubMenuService
{
    private readonly IApiClient _apiClient;

    public SystemSubMenuService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<SystemSubMenuDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<SystemSubMenuDto>>>(
                $"SystemSubMenus/GetSystemSubMenus?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<SystemSubMenuDto>();
    }

    public async Task<SystemSubMenuDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<SystemSubMenuDto>>(
                $"SystemSubMenus/{id}");

        return response.Data;
    }
    public async Task<List<SystemSubMenuDto>?> GetSubSytemListBySystemMenuId(int systemMenuId)
    {
        var response =
            await _apiClient.GetAsync<ApiResponse<PagedResult<SystemSubMenuDto>>>(
                $"SystemSubMenus/SubSytemMenusBySystemMenuId?SystemMenuId={systemMenuId}");

        return response?.Data?.Items;
    }


    public async Task<bool> CreateAsync(SystemSubMenuDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "SystemSubMenus/CreateSystemSubMenu",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(SystemSubMenuDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "SystemSubMenus/UpdateSystemSubMenu",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"SystemSubMenus/DeleteSystemSubMenu?SystemSubMenuId={id}",
                new { });

        return response.Success;
    }
}