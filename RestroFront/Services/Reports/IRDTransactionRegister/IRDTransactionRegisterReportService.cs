using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class IRDTransactionRegisterReportService : IIRDTransactionRegisterReportService
{
    private readonly IApiClient _apiClient;

    public IRDTransactionRegisterReportService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<IRDTransactionRegisterDto>> GetIRDTransactionRegisterReportAsync(
          int branchId,
         DateTime? fromDate,
        DateTime? toDate,
        string? fiscalYear,
        string? UserId)
    {
        var url =
            $"IRDTransactionRegisterReports/GetIRDTransactionRegisterReports" +
            $"?BranchId={branchId}" +
            $"&FromDate={fromDate:yyyy-MM-dd}" +
            $"&ToDate={toDate:yyyy-MM-dd}" +
            $"&FiscalYear={fiscalYear}" +
            $"&UserId={UserId}";

        var response =
            await _apiClient.GetAsync<ApiResponse<List<IRDTransactionRegisterDto>>>(url);

        return response.Data ?? new List<IRDTransactionRegisterDto>();
    }
}