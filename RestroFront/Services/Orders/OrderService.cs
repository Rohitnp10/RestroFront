using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.Orders;
using RestroFront.Models.DTOs.Setup;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class OrderService : IOrderService
{
    private readonly IApiClient _apiClient;

    public OrderService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<OrdersDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<OrdersDto>>>(
                $"Orders/GetOrders?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<OrdersDto>();
    }

    public async Task<List<OrderListDto>> GetOrdersAsync(
      int branchId,
      int? ordersId = null,
      int? status = null,
      string? search = null)
    {
        try
        {
            var response = await _apiClient.GetAsync<ApiResponse<PagedResult<OrderListDto>>>(
            $"Orders/GetOrderLists?BranchId={branchId}&OrderId={ordersId}&Status={status}&Search={search}");

            return response.Data?.Items ?? new List<OrderListDto>();
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<List<OrderDetailResponseDto>> GetOrdersDetailByOrderId(
  int OrderId, int BranchId)
    {
        try
        {
            var response = await _apiClient.GetAsync<ApiResponse<List<OrderDetailResponseDto>>>(
            $"Orders/GetOrdersDetailsByOrderId?OrderId={OrderId}&BranchId={BranchId}");

            return response.Data ?? new List<OrderDetailResponseDto>();
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<OrdersDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<OrdersDto>>(
                $"Orders/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(OrdersDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Orders/CreateOrder",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(OrdersDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Orders/UpdateOrder",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"Orders/DeleteOrder?OrderId={id}",
                new { });

        return response.Success;
    }


    public MenuOrderUiDto BuildMenuTree(MenuHierarchyResponseDto dto)
    {
        var menuLookup = dto.MenuDtos.ToLookup(x => x.MenuHeaderId);
        var variationLookup = dto.MenuVariationDtos.ToLookup(x => x.MenuId);
        var addonLookup = dto.MenuAddonDtos.ToLookup(x => x.MenuId);

        var headers = dto.MenuHeaderDtos
            .Select(header => new MenuHeaderNode
            {
                MenuHeaderId = header.MenuHeaderId,
                Title = header.Title,

                Menus = menuLookup[header.MenuHeaderId]
                    .Select(menu => new MenuNode
                    {
                        MenuId = menu.MenuId,
                        MenuHeaderId = header.MenuHeaderId,
                        Name = menu.Name,
                        Price = menu.Price,
                        ImagePath = menu.ImagePath,
                        Variations = variationLookup[menu.MenuId].ToList(),
                        Addons = addonLookup[menu.MenuId].ToList()
                    })
                    .ToList()
            })
            .ToList();

        return new MenuOrderUiDto
        {
            Headers = headers
        };
    }

    public async Task<ModifyOrderDto> GetAllOrderInfoByOrderId(int OrderId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<ModifyOrderDto>>(
                $"Orders/GetOrdersInfoByOrderId?OrderId={OrderId}");

        return response.Data;
    }

    public async Task<ApiResponse<int>> SplitOrder(SplitOrderDto dto)
    {
        var response =
            await _apiClient.PostAsync<ApiResponse<int>>(
                "Orders/SplitOrder",
                dto);

        return response;
    }

    public async Task<bool> CreateComplimentary(ComplimentaryCreateDto model)
    {

        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
            "Orders/CreateComplimentary",
            model);


        return response.Success;

    }


    public async Task<bool> OrderCancellation(OrderCancellationDto model)
    {

        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
            "Orders/CreateOrderCancellation",
            model);


        return response.Success;

    }



}