using RestroFront.Interfaces;
using RestroFront.Interfaces.YearClose;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.YearClose;
using RestaurantManagementSystem.Application.DTOs.MaterializedViewMigrationData;


namespace RestroFront.Services.YearClose;

public class FiscalYearService : IFiscalYearService
{
    private readonly IApiClient _apiClient;

    public FiscalYearService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<FiscalYearRolloverCheckDto?> CheckFiscalYearRolloverAsync(
        int branchId, string currentFiscalYear, string? overrideToken = null)
    {
        var url = $"FiscalYear/check-rollover?branchId={branchId}&currentFiscalYear={Uri.EscapeDataString(currentFiscalYear)}";

        var response = overrideToken != null
            ? await _apiClient.GetAsync<ApiResponse<FiscalYearRolloverCheckDto>>(url, overrideToken)
            : await _apiClient.GetAsync<ApiResponse<FiscalYearRolloverCheckDto>>(url);

        return response?.Data;
    }

    public async Task<bool> ApplyFiscalYearRolloverAsync(
        int branchId, string newFiscalYear, string modifiedBy, string? overrideToken = null)
    {
        var body = new { BranchId = branchId, NewFiscalYear = newFiscalYear, ModifiedBy = modifiedBy };

        var response = overrideToken != null
            ? await _apiClient.PostAsync<ApiResponse<bool>>("FiscalYear/apply-rollover", body, overrideToken)
            : await _apiClient.PostAsync<ApiResponse<bool>>("FiscalYear/apply-rollover", body);

        return response?.Data ?? false;
    }

    public async Task<List<MaterializedViewMigrationDataDto>> GetAllMaterializedViewMigrationDataAsync()
    {
        var response = await _apiClient
            .GetAsync<ApiResponse<List<MaterializedViewMigrationDataDto>>>(
                "irdAliaDataImport/GetAll");

        return response?.Data ?? new List<MaterializedViewMigrationDataDto>();
    }

    public async Task<ExcelImportResultDto?> ImportMaterializedViewMigrationDataAsync(IFormFile file)
    {
        using var form = new MultipartFormDataContent();

        using var stream = file.OpenReadStream();

        var fileContent = new StreamContent(stream);

        fileContent.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);

        form.Add(fileContent, "file", file.FileName);

        var response = await _apiClient.PostMultipartAsync<ExcelImportResultDto>(
            "irdAliaDataImport/Import",
            form);

        return response.Data;
    }


}