using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class SalesDetailReportService : ISalesDetailReportService
{
    private readonly IApiClient _apiClient;

    public SalesDetailReportService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<SalesDetailReportDto>> GetSalesDetailReportAsync(
          DateTime fromDate,
        DateTime toDate,
        int branchId,
        int? outletId,
        string? orderType,
        int? menuId,
        string? UserId)
    {
        var url =
            $"SalesDetailReports/GetSalesDetailReports" +
            $"?fromDate={fromDate:yyyy-MM-dd}" +
            $"&toDate={toDate:yyyy-MM-dd}" +
            $"&BranchId={branchId}" +
            $"&OutletId={outletId}" +
            $"&OrderType={orderType}" +
            $"&MenuId={menuId}" +
            $"&UserId={UserId}";

        var response =
            await _apiClient.GetAsync<ApiResponse<List<SalesDetailReportDto>>>(url);

        return response.Data ?? new List<SalesDetailReportDto>();
    }
}