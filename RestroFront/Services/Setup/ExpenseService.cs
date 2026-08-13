using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class ExpenseService : IExpenseService
{
    private readonly IApiClient _apiClient;

    public ExpenseService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<ExpenseDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<ExpenseDto>>>(
                $"Expenses/GetExpenses?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<ExpenseDto>();
    }

    public async Task<ExpenseDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<ExpenseDto>>(
                $"Expenses/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(ExpenseDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Expenses/CreateExpense",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(ExpenseDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Expenses/UpdateExpense",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"Expenses/DeleteExpense?ExpenseId={id}",
                new { });

        return response.Success;
    }
}