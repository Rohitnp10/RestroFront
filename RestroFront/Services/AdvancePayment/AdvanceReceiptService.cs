using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Bill;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class AdvanceReceiptService : IAdvanceReceiptService
{
    private readonly IApiClient _apiClient;

    public AdvanceReceiptService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<AdvanceReceiptDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<AdvanceReceiptDto>>>(
                $"AdvanceReceipts/GetAdvanceReceipts?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<AdvanceReceiptDto>();
    }

    public async Task<AdvanceReceiptDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<AdvanceReceiptDto>>(
                $"AdvanceReceipts/{id}");

        return response.Data;
    }

    public async Task<ApiResponse<int>> CreateAsync(AdvanceReceiptDto model)
    {
        return await _apiClient.PostAsync<ApiResponse<int>>(
            "AdvanceReceipts/CreateAdvanceReceipt",
            model);
    }

    public async Task<bool> UpdateAsync(AdvanceReceiptDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "AdvanceReceipts/UpdateAdvanceReceipt",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"AdvanceReceipts/DeleteAdvanceReceipt?AdvanceReceiptId={id}",
                new { });

        return response.Success;
    }


    public async Task<List<AdvanceReceiptDto>?> GetAllByDebtorId(int DebtorId, int BranchId)
    {

        var response =
           await _apiClient
           .GetAsync<ApiResponse<List<AdvanceReceiptDto>>>(
               $"AdvanceReceipts/GetAllAdvanceByDebtorId?DebtorId={DebtorId}&BranchId={BranchId}");

        return response.Data;
    }


       public async Task<bool> CheckIfAdvanceReceiptExistsByDebtorId(int DebtorId, int BranchId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<bool>>(
                $"AdvanceReceipts/CheckAllAdvanceByDebtorId?DebtorId={DebtorId}&BranchId={BranchId}");

        return response.Data;
    }


}