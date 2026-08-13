using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.Orders;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class OrderReturnService : IOrderReturnService
{
    private readonly IApiClient _apiClient;

    public OrderReturnService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<OrderReturnDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<OrderReturnDto>>>(
                $"OrderReturns/GetOrderReturns?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<OrderReturnDto>();
    }

    public async Task<OrderReturnDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<OrderReturnDto>>(
                $"OrderReturns/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(OrderReturnDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "OrderReturns/CreateOrderReturn",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(OrderReturnDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "OrderReturns/UpdateOrderReturn",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"OrderReturns/DeleteOrderReturn?OrderReturnId={id}",
                new { });

        return response.Success;
    }
}