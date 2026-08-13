using DocumentFormat.OpenXml.Wordprocessing;
using RestaurantManagementSystem.Application.DTOs.Printer;
using RestaurantManagementSystem.Application.DTOs.Printing;
using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class PrinterService : IPrinterService
{
    private readonly IApiClient _apiClient;

    public PrinterService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<PrinterDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<PrinterDto>>>(
                $"Printers/GetPrinters?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<PrinterDto>();
    }

    public async Task<PrinterDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PrinterDto>>(
                $"Printers/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(PrinterDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Printers/CreatePrinter",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(PrinterDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Printers/UpdatePrinter",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"Printers/DeletePrinter?PrinterId={id}",
                new { });

        return response.Success;
    }

    public async Task<List<PrinterStatusDto>> getPrinterStatus()
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<List<PrinterStatusDto>>>(
                $"PrintJobs/PrinterStatus");

        return response.Data ?? new List<PrinterStatusDto>();

    }
}