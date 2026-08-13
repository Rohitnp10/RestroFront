using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class ItemSaleSummaryReportService : IItemSaleSummaryReportService
{
    private readonly IApiClient _apiClient;

    public ItemSaleSummaryReportService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<ItemSaleSummaryReportDto>> GetItemSaleSummaryReportAsync(
          DateTime fromDate,
        DateTime toDate,
        int branchId,
        int? menuHeaderId,
        int? outletId,
        string? UserId)
    {
        var url =
            $"ItemSaleSummaryReports/GetItemSaleSummaryReports" +
            $"?FromDate={fromDate:yyyy-MM-dd}" +
            $"&ToDate={toDate:yyyy-MM-dd}" +
            $"&BranchId={branchId}" +
            $"&MenuHeaderId={menuHeaderId}" +
            $"&OutletId={outletId}"+
            $"&UserId={UserId}";

        var response =
            await _apiClient.GetAsync<ApiResponse<List<ItemSaleSummaryReportDto>>>(url);

        return response.Data ?? new List<ItemSaleSummaryReportDto>();
    }
}