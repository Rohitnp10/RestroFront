using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class PurchaseExpenseService : IPurchaseExpenseService
{
    private readonly IApiClient _apiClient;

    public PurchaseExpenseService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<PurchaseExpenseDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<PurchaseExpenseDto>>>(
                $"PurchaseExpenses/GetPurchaseExpenses?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<PurchaseExpenseDto>();
    }

    public async Task<PurchaseExpenseDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PurchaseExpenseDto>>(
                $"PurchaseExpenses/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(PurchaseExpenseDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "PurchaseExpenses/CreatePurchaseExpense",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(PurchaseExpenseDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "PurchaseExpenses/UpdatePurchaseExpense",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"PurchaseExpenses/DeletePurchaseExpense?PurchaseExpenseId={id}",
                new { });

        return response.Success;
    }

    public async Task<PagedResult<PurchaseExpenseDto>> GetAllAsync(
       DateOnly? fromDate = null,
       DateOnly? toDate = null,
        int? SupplierId = null,
       string? userId = null)
    {
        var query = $"PurchaseExpenses/GetPurchaseExpenseFilterList?FromDate={fromDate:yyyy-MM-dd}&ToDate={toDate:yyyy-MM-dd}&SupplierId={SupplierId}&UserId={userId}";

        var response = await _apiClient.GetAsync<ApiResponse<PagedResult<PurchaseExpenseDto>>>(query);

        return response.Data ?? new PagedResult<PurchaseExpenseDto>();
    }
}