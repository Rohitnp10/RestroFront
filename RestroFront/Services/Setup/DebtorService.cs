using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.Setup;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class DebtorService : IDebtorService
{
    private readonly IApiClient _apiClient;

    public DebtorService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<DebtorDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<DebtorDto>>>(
                $"Debtor/GetDebtor?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<DebtorDto>();
    }

    public async Task<DebtorDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<DebtorDto>>(
                $"Debtor/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(DebtorDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Debtor/CreateDebtor",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(DebtorDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Debtor/UpdateDebtor",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"Debtor/DeleteDebtor?DebtorId={id}",
                new { });

        return response.Success;
    }


    public async Task<List<DebtorBalanceDto>> GetDebtorBalanceAsync(
        int? debtorId,
        int? branchId,
        int? paymentOptionId)
    {
        var url =
            $"DebtorBalances/GetDebtorBalances" +
            $"?DebtorId={debtorId}" +
            $"&orderStatus={branchId}" +
            $"&paymentOptionId={paymentOptionId}";

        var response =
            await _apiClient.GetAsync<ApiResponse<List<DebtorBalanceDto>>>(url);

        return response.Data ?? new List<DebtorBalanceDto>();
    }


    public async Task<List<DebtorTransactionHistoryDto>> GetDebtorTransactionHistoryAsync(
        int debtorId,
        int? branchId,
        DateTime? fromDate,
        DateTime? toDate,
        int? paymentOptionId)
    {
        var url =
     $"DebtorTransactionHistorys/GetDebtorTransactionHistory" +
     $"?DebtorId={debtorId}" +
     $"&BranchId={branchId}" +
     $"&fromDate={fromDate:yyyy-MM-dd}" +
     $"&toDate={toDate:yyyy-MM-dd}" +
     $"&PaymentOptionId={paymentOptionId}";

        var response =
            await _apiClient.GetAsync<ApiResponse<List<DebtorTransactionHistoryDto>>>(url);

        return response.Data ?? new List<DebtorTransactionHistoryDto>();
    }
}