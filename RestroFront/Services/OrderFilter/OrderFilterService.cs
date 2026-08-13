using Microsoft.CodeAnalysis.Operations;
using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.FilterOrder;
using RestroFront.Models.DTOs.Bill;
using RestroFront.Models.DTOs.Common;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RestroFront.Services.OrderFilter;

public class OrderFilterService : IOrderFilterService
{
    private readonly IApiClient _apiClient;

    public OrderFilterService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<OrdersFilterDto>> GetOrderFilter(
        DateTime? FromDate, DateTime? ToDate, int? branchId,
      string? searchFilter,
      int? status, int? orderType)
    {
        //var response =
        //    await _apiClient
        //    .GetAsync<ApiResponse<PagedResult<OrdersFilterDto>>>(
        //        $"Orders/FilterOrders?searchFilter={Uri.EscapeDataString(searchFilter ?? string.Empty)}" +
        //        $"&status={status}&orderType={orderType}");
        var url =
            $"Orders/FilterOrders" +
            $"?FromDate={FromDate:yyyy-MM-dd}" +
            $"&ToDate={ToDate:yyyy-MM-dd}" +
            $"&BranchId={branchId}" +
            $"&searchFilter={searchFilter}" +
            $"&status={status}" +
            $"&orderType={orderType}";

        var response =
            await _apiClient.GetAsync<ApiResponse<PagedResult<OrdersFilterDto>>>(url);

        return response?.Data?.Items ?? new List<OrdersFilterDto>();
    }


}
