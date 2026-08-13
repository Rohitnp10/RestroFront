using RestaurantManagementSystem.Application.DTOs.Dashboard;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Dashboard;
using RestroFront.Models.DTOs.Common;

namespace RestroFront.Services.Dashboard;

public class DashboardApiService : IDashboardApiService
{
    private readonly IApiClient _apiClient;

    public DashboardApiService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }


    public async Task<DashboardStatCardsDto?> GetStatCardsAsync(int? branchId, DateTime fromDate, DateTime toDate)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<DashboardStatCardsDto>>(
                $"Dashboard/GetStatCards?branchId={branchId}&fromDate={fromDate:yyyy-MM-dd}&toDate={toDate:yyyy-MM-dd}");

        return response.Data;
    }

    public async Task<List<MonthlySalesTrendDto>> GetMonthlySalesTrendAsync(int? branchId, int year)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<List<MonthlySalesTrendDto>>>(
                $"Dashboard/GetMonthlySalesTrend?branchId={branchId}&year={year}");

        return response.Data ?? new List<MonthlySalesTrendDto>();
    }

    public async Task<List<TopSellingItemDto>> GetTopSellingItemsAsync(int? branchId, DateTime fromDate, DateTime toDate, int topN = 5)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<List<TopSellingItemDto>>>(
                $"Dashboard/GetTopSellingItems?branchId={branchId}&fromDate={fromDate:yyyy-MM-dd}&toDate={toDate:yyyy-MM-dd}&topN={topN}");

        return response.Data ?? new List<TopSellingItemDto>();
    }

    public async Task<List<SalesByPaymentMethodDto>> GetSalesByPaymentMethodAsync(int? branchId, DateTime fromDate, DateTime toDate)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<List<SalesByPaymentMethodDto>>>(
                $"Dashboard/GetSalesByPaymentMethod?branchId={branchId}&fromDate={fromDate:yyyy-MM-dd}&toDate={toDate:yyyy-MM-dd}");

        return response.Data ?? new List<SalesByPaymentMethodDto>();
    }

    public async Task<List<SalesByCategoryDto>> GetSalesByCategoryAsync(int? branchId, DateTime fromDate, DateTime toDate, int topN = 5)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<List<SalesByCategoryDto>>>(
                $"Dashboard/GetSalesByCategory?branchId={branchId}&fromDate={fromDate:yyyy-MM-dd}&toDate={toDate:yyyy-MM-dd}&topN={topN}");

        return response.Data ?? new List<SalesByCategoryDto>();
    }

    public async Task<List<CashCreditTotalDto>> GetCashCredtiTotalAsync(int? branchId, DateTime fromDate, DateTime toDate)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<List<CashCreditTotalDto>>>(
                $"Dashboard/GetCashCreditTotal?branchId={branchId}&fromDate={fromDate:yyyy-MM-dd}&toDate={toDate:yyyy-MM-dd}");

        return response.Data ?? new List<CashCreditTotalDto>();
    }

    public async Task<CurrentOrderandTableSummary> GetCurrentOrderandTableSummary(DateTime fromDate, DateTime toDate)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<CurrentOrderandTableSummary>>(
                $"Dashboard/GetCurrentOrderandTableSummary?fromDate={fromDate:yyyy-MM-dd}&toDate={toDate:yyyy-MM-dd}");

        return response.Data ?? new CurrentOrderandTableSummary();
    }


}