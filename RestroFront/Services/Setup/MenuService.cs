using Microsoft.AspNetCore.Mvc.RazorPages;
using RestaurantManagementSystem.Application.Dtos.MenuFilter;
using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.Orders;
using RestroFront.Models.DTOs.Setup.MenuCardDtos;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class MenuService : IMenuService
{
    private readonly IApiClient _apiClient;

    public MenuService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<MenuDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        try
        {
            var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<MenuDto>>>(
                $"Menus/GetMenus?page={page}&pageSize={pageSize}&search={search}");

            return response.Data ?? new PagedResult<MenuDto>();
        }
        catch (Exception)
        {

            throw;
        }
    }


    public async Task<MenuHierarchyResponseDto> GetAllMenuHierarchyAsync(
    int page = 1,
    int pageSize = 10,
    string? search = null)
    {
        try
        {
            var response =
            await _apiClient
            .GetAsync<ApiResponse<MenuHierarchyResponseDto>>(
                $"Menus/GetMenuHierarchy?page={page}&pageSize={pageSize}&search={search}");

            return response.Data ?? new MenuHierarchyResponseDto();
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<List<MenuDto>?> GetByIdsAsync(List<int> ids)
    {
        try
        {
            var query = string.Join("&menuIds=", ids);

            var url = $"Menus/GetMenusByIds?menuIds={query}";

            Console.WriteLine($"URL => {url}");

            var response =
                await _apiClient.GetAsync<ApiResponse<PagedResult<MenuDto>>>(url);

            return response.Data?.Items ?? new List<MenuDto>();
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<MenuDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<MenuDto>>(
                $"Menus/{id}");

        return response.Data;
    }

    public async Task<int> CreateAsync(MenuDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Menus/CreateMenu",
                model);

        return response.Data;
    }

    public async Task<bool> UpdateAsync(MenuDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Menus/UpdateMenu",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"Menus/DeleteMenu?MenuId={id}",
                new { });

        return response.Success;
    }



    //public MenuOrderUiDto BuildMenuTree(MenuHierarchyResponseDto data)
    //{
    //    try
    //    {
    //        var result = new MenuOrderUiDto();

    //        result.Headers = data.MenuHeaderDtos.Select(h => new MenuHeaderNode
    //        {
    //            MenuHeaderId = h.MenuHeaderId,
    //            Title = h.Title,

    //            Menus = data.MenuDtos
    //                .Where(m => m.MenuHeaderId == h.MenuHeaderId)
    //                .Select(m => new MenuNode
    //                {
    //                    MenuId = m.MenuId,
    //                    MenuHeaderId = h.MenuHeaderId,
    //                    Name = m.Name,
    //                    Price = m.Price,

    //                    Variations = data.MenuVariationDtos
    //                        .Where(v => v.MenuId == m.MenuId)
    //                        .ToList(),

    //                    Addons = data.MenuAddonDtos
    //                        .Where(a => a.MenuId == m.MenuId)
    //                        .ToList()
    //                }).ToList()

    //        }).ToList();

    //        return result;
    //    }
    //    catch (Exception)
    //    {

    //        throw;
    //    }
    //}

    public MenuOrderUiDto BuildMenuTree(MenuHierarchyResponseDto data)
    {
        if (data == null)
            throw new ArgumentNullException(nameof(data));

        var menuLookup =
            data.MenuDtos.ToLookup(x => x.MenuHeaderId);

        var variationLookup =
            data.MenuVariationDtos.ToLookup(x => x.MenuId);

        var addonLookup =
            data.MenuAddonDtos.ToLookup(x => x.MenuId);

        return new MenuOrderUiDto
        {
            Headers = data.MenuHeaderDtos
                .Select(header => new MenuHeaderNode
                {
                    MenuHeaderId = header.MenuHeaderId,
                    Title = header.Title,

                    Menus = menuLookup[header.MenuHeaderId]
                        .Select(menu => new MenuNode
                        {
                            MenuId = menu.MenuId,
                            MenuHeaderId = menu.MenuHeaderId,
                            Name = menu.Name,
                            Price = menu.Price,
                            ImagePath = menu.ImagePath,
                            Variations = variationLookup[menu.MenuId].ToList(),
                            Addons = addonLookup[menu.MenuId].ToList()

                        }).ToList()

                }).ToList()
        };
    }




    //CheckIfExists for MenuHeader,Menu, MenuVariation, MenuAddon
    public async Task<bool> CheckMenuHeaderExistsByMenuHeaderId(int MenuHeaderId, int BranchId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<bool>>(
                $"OrdersDetails/CheckMenuHeaderExistsByMenuHeaderId?MenuHeaderId={MenuHeaderId}&BranchId={BranchId}");

        return response.Data;
    }

    public async Task<bool> CheckMenuExistsByMenuId(int MenuId, int BranchId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<bool>>(
                $"OrdersDetails/CheckMenuExistsByMenuId?MenuId={MenuId}&BranchId={BranchId}");

        return response.Data;
    }

    public async Task<bool> CheckMenuVariationExistsByMenuVariationId(int MenuVariationId, int BranchId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<bool>>(
                $"OrdersDetails/CheckMenuVariationExistsByMenuVariationId?MenuVariationId={MenuVariationId}&BranchId={BranchId}");

        return response.Data;
    }

    public async Task<bool> CheckMenuAddonExistsByMenuAddonId(int MenuAddonId, int BranchId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<bool>>(
                $"OrdersDetails/CheckMenuAddonExistsByMenuAddonId?MenuAddonId={MenuAddonId}&BranchId={BranchId}");

        return response.Data;
    }

    public async Task<bool> CheckMenuToppingExistsByMenuToppingId(int MenuToppingId, int BranchId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<bool>>(
                $"OrdersDetails/CheckMenuToppingExistsByMenuToppingId?MenuToppingId={MenuToppingId}&BranchId={BranchId}");

        return response.Data;
    }


    //MenuCard

    public async Task<MenuCardResponseDto> GetMenuCardAsync(int branchId)
    {
        var response = await _apiClient.GetAsync<ApiResponse<MenuCardResponseDto>>(
            $"MenuCard/GetMenuCard?branchId={branchId}");

        return response?.Data ?? new MenuCardResponseDto();
    }

    public async Task<MenuFilterResultDto> SearchMenusAsync(
      string? searchText,
      int branchId,
      int? menuHeaderId = null,
      int pageNumber = 1,
      int pageSize = 30)
    {
        var url =
            $"MenuFilter/GetMenuFilter" +
            $"?searchText={Uri.EscapeDataString(searchText ?? string.Empty)}" +
            $"&branchId={branchId}" +
            $"&pageNumber={pageNumber}" +
            $"&pageSize={pageSize}";

        if (menuHeaderId.HasValue)
        {
            url += $"&menuHeaderId={menuHeaderId.Value}";
        }

        var response = await _apiClient.GetAsync<ApiResponse<MenuFilterResultDto>>(url);

        return response?.Data ?? new MenuFilterResultDto();
    }


}