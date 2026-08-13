using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class SalesRegisterReportService : ISalesRegisterReportService
{
    private readonly IApiClient _apiClient;

    public SalesRegisterReportService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<SalesRegisterReportDto>> GetSalesRegisterReportAsync(
      DateTime fromDate,
        DateTime toDate,
        int branchId,
        int? outletId,
        string? UserId)
    {
        var url =
            $"SalesRegisterReports/GetSalesRegisterReports" +
            $"?FromDate={fromDate:yyyy-MM-dd}" +
            $"&ToDate={toDate:yyyy-MM-dd}" +
            $"&BranchId={branchId}" +
            $"&OutletId={outletId}" +
            $"&UserId={UserId}";

        var response =
            await _apiClient.GetAsync<ApiResponse<List<SalesRegisterReportDto>>>(url);

        return response.Data ?? new List<SalesRegisterReportDto>();
    }
}