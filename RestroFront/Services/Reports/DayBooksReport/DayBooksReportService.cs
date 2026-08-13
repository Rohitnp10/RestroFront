using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class DayBooksReportService : IDayBooksReportService
{
    private readonly IApiClient _apiClient;

    public DayBooksReportService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<DayBookReportDto> GetDayBooksReportAsync(
     DateTime reportDate,
     int branchId)
    {
        var url =
            $"DayBooksReports/GetDayBooksReport" +
            $"?ReportDate={reportDate:yyyy-MM-dd}" +
            $"&BranchId={branchId}";

        var response = await _apiClient.GetAsync<ApiResponse<DayBookReportDto>>(url);

        return response?.Data ?? new DayBookReportDto();
    }
}