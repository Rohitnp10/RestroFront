using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class BillPrintHistoryService : IBillPrintHistoryService
{
    private readonly IApiClient _apiClient;

    public BillPrintHistoryService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<BillPrintHistoryDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<BillPrintHistoryDto>>>(
                $"BillPrintHistorys/GetBillPrintHistorys?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<BillPrintHistoryDto>();
    }

    public async Task<BillPrintHistoryDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<BillPrintHistoryDto>>(
                $"BillPrintHistorys/{id}");

        return response.Data;
    }

    public async Task<BillPrintHistoryDto?> GetLatestPrintAsync(int BillId)
    {
        var response =
       await _apiClient
       .GetAsync<ApiResponse<BillPrintHistoryDto>>(
           $"BillPrintHistorys/GetLatestBillPrintHistory?BillId={BillId}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(BillPrintHistoryDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "BillPrintHistorys/CreateBillPrintHistory",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(BillPrintHistoryDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "BillPrintHistorys/UpdateBillPrintHistory",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"BillPrintHistorys/DeleteBillPrintHistory?BillPrintHistoryId={id}",
                new { });

        return response.Success;
    }
}