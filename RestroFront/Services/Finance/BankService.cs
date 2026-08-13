using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class BankService : IBankService
{
    private readonly IApiClient _apiClient;

    public BankService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<BankDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<BankDto>>>(
                $"Banks/GetBanks?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<BankDto>();
    }

    public async Task<List<BankDto>> GetAllBanksAsync(
    int? BankId,
    int BranchId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<List<BankDto>>>(
                $"Banks/GetBankLists?BankId={BankId}&BranchId={BranchId}");

        return response.Data ?? new List<BankDto>();
    }


    public async Task<BankDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<BankDto>>(
                $"Banks/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(BankDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Banks/CreateBank",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(BankDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Banks/UpdateBank",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"Banks/DeleteBank?BankId={id}",
                new { });

        return response.Success;
    }

    public async Task<BankTransactionSummaryDto> GetBankTransactionHistoryAsync(
        int BankId,
        int? branchId,
        DateTime? fromDate,
        DateTime? toDate)
    {
        var url =
     $"BankTransactionHistorys/GetBankTransactionHistory" +
     $"?BankId={BankId}" +
     $"&BranchId={branchId}" +
     $"&fromDate={fromDate:yyyy-MM-dd}" +
     $"&toDate={toDate:yyyy-MM-dd}";

        var response =
            await _apiClient.GetAsync<ApiResponse<BankTransactionSummaryDto>>(url);

        return response.Data ?? new BankTransactionSummaryDto();
    }


    public async Task<bool> CheckBankExistsInCashInOutByBankId(int BankId, int BranchId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<bool>>(
                $"Banks/CheckBankExistsInCashInOutByBankId?BankId={BankId}&BranchId={BranchId}");

        return response.Data;
    }

    public async Task<bool> CheckBankExistsInBankInOutByBankId(int BankId, int BranchId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<bool>>(
                $"Banks/CheckBankExistsInBankInOutByBankId?BankId={BankId}&BranchId={BranchId}");

        return response.Data;
    }


}