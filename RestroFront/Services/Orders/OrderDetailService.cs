using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.ViewModels.Orders;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class OrderDetailService : IOrderDetailService
{
    private readonly IApiClient _apiClient;

    public OrderDetailService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<OrdersDetailDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<OrdersDetailDto>>>(
                $"OrderDetails/GetOrderDetails?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<OrdersDetailDto>();
    }

    public async Task<OrdersDetailDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<OrdersDetailDto>>(
                $"OrdersDetails/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(OrdersDetailDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "OrderDetails/CreateOrderDetail",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(OrdersDetailDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "OrdersDetails/UpdateOrdersDetail",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"OrderDetails/DeleteOrderDetail?OrderDetailId={id}",
                new { });

        return response.Success;
    }
}