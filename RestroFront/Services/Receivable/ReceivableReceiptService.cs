using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class ReceivableReceiptService : IReceivableReceiptService
{
    private readonly IApiClient _apiClient;

    public ReceivableReceiptService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<ReceivableReceiptDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<ReceivableReceiptDto>>>(
                $"ReceivableReceipts/GetReceivableReceipts?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<ReceivableReceiptDto>();
    }

    public async Task<ReceivableReceiptDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<ReceivableReceiptDto>>(
                $"ReceivableReceipts/{id}");

        return response.Data;
    }

    public async Task<ApiResponse<int>> CreateAsync(ReceivableReceiptDto model)
    {
        //var response =
        //    await _apiClient
        //    .PostAsync<ApiResponse<ReceivableReceiptDto>>(
        //        "ReceivableReceipts/CreateReceivableReceipt",
        //        model);

        //return response;
        return await _apiClient.PostAsync<ApiResponse<int>>(
           "ReceivableReceipts/CreateReceivableReceipt",
           model);
    }

    public async Task<bool> UpdateAsync(ReceivableReceiptDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "ReceivableReceipts/UpdateReceivableReceipt",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"ReceivableReceipts/DeleteReceivableReceipt?ReceivableReceiptId={id}",
                new { });

        return response.Success;
    }


}