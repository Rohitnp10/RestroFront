using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class ItemCancellationReportService : IItemCancellationReportService
{
    private readonly IApiClient _apiClient;

    public ItemCancellationReportService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<ItemCancellationReportDto>> GetItemCancellationReportAsync(
          DateTime? fromDate,
     DateTime? toDate,
     int branchId,
     int? outletId,
     string? UserId)
    {
        var url =
            $"ItemCancellationReports/GetItemCancellationReports" +
            $"?FromDate={fromDate:yyyy-MM-dd}" +
            $"&ToDate={toDate:yyyy-MM-dd}" +
            $"&BranchId={branchId}" +
            $"&OutletId={outletId}"+
            $"&UserId={UserId}";

        var response =
            await _apiClient.GetAsync<ApiResponse<List<ItemCancellationReportDto>>>(url);

        return response.Data ?? new List<ItemCancellationReportDto>();
    }
}