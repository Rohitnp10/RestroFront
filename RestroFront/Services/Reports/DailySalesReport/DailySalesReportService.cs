using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class DailySalesReportService : IDailySalesReportService
{
    private readonly IApiClient _apiClient;

    public DailySalesReportService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<DailySalesReportDto> GetDailySalesReportAsync(
     DateTime reportDate,
     int branchId,
     int? outletId,
     string? UserId)
    {
        var url =
            $"DailySalesReports/GetDailySalesReports" +
            $"?ReportDate={reportDate:yyyy-MM-dd}" +
            $"&BranchId={branchId}" +
            $"&UserId={UserId}";

        if (outletId.HasValue)
        {
            url += $"&OutletId={outletId.Value}";
        }

        var response = await _apiClient.GetAsync<ApiResponse<DailySalesReportDto>>(url);

        return response?.Data ?? new DailySalesReportDto();
    }
}