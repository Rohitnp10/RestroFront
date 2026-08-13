using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class SalesReportService : ISalesReportService
{
    private readonly IApiClient _apiClient;

    public SalesReportService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<SalesReportDto>> GetSalesReportAsync(
        DateTime fromDate,
        DateTime toDate,
        int? orderStatus = null,
        string? billingStatus = null)
    {
        var url =
            $"SalesReports/GetSalesReports" +
            $"?fromDate={fromDate:yyyy-MM-dd}" +
            $"&toDate={toDate:yyyy-MM-dd}" +
            $"&orderStatus={orderStatus}" +
            $"&billingStatus={billingStatus}";

        var response =
            await _apiClient.GetAsync<ApiResponse<List<SalesReportDto>>>(url);

        return response.Data ?? new List<SalesReportDto>();
    }
}