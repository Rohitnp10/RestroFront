using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class CashierDaySummaryReportService : ICashierDaySummaryReportService
{
    private readonly IApiClient _apiClient;

    public CashierDaySummaryReportService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<CashierDaySummaryReportDto> GetCashierDaySummaryReportAsync(
     DateTime reportDate,
     int branchId,
     int? outletId)
    {
        var url =
            $"CashierDaySummaryReports/GetCashierDaySummaryReports" +
            $"?ReportDate={reportDate:yyyy-MM-dd}" +
            $"&BranchId={branchId}";

        if (outletId.HasValue)
        {
            url += $"&OutletId={outletId.Value}";
        }

        var response = await _apiClient.GetAsync<ApiResponse<CashierDaySummaryReportDto>>(url);

        return response?.Data ?? new CashierDaySummaryReportDto();
    }
}