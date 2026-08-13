using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class SalesSummaryReportService : ISalesSummaryReportService
{
    private readonly IApiClient _apiClient;

    public SalesSummaryReportService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<SalesSummaryReportDto>> GetSalesSummaryReportAsync(
               DateTime fromDate,
        DateTime toDate,
        int branchId,
        int? outletId,
        string? orderType = null,
        string? UserId = null)
    {
        var url =
            $"SalesSummaryReports/GetSalesSummaryReports" +
            $"?FromDate={fromDate:yyyy-MM-dd}" +
            $"&ToDate={toDate:yyyy-MM-dd}" +
            $"&BranchId={branchId}" +
            $"&OutletId={outletId}" +
            $"&OrderType={orderType}" +
            $"&UserId={UserId}";

        var response =
            await _apiClient.GetAsync<ApiResponse<List<SalesSummaryReportDto>>>(url);

        return response.Data ?? new List<SalesSummaryReportDto>();
    }
}