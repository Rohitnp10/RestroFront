using RestaurantManagementSystem.Application.DTOs.Reports_Dto.Bank;
using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class BankReportService : IBankReportService
{
    private readonly IApiClient _apiClient;

    public BankReportService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<BankReportSummaryDto> GetBankReportAsync(
     DateTime reportDate,
     int branchId)
    {
        var url =
            $"BankReports/GetBankReport" +
            $"?ReportDate={reportDate:yyyy-MM-dd}" +
            $"&BranchId={branchId}";

        var response = await _apiClient.GetAsync<ApiResponse<BankReportSummaryDto>>(url);

        return response?.Data ?? new BankReportSummaryDto();
    }
}