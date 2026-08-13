using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class CashInOutService : ICashInOutService
{
    private readonly IApiClient _apiClient;

    public CashInOutService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<CashInOutDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<CashInOutDto>>>(
                $"CashInOuts/GetCashInOuts?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<CashInOutDto>();
    }

    public async Task<CashInOutDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<CashInOutDto>>(
                $"CashInOuts/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(CashInOutDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "CashInOuts/CreateCashInOut",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(CashInOutDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "CashInOuts/UpdateCashInOut",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"CashInOuts/DeleteCashInOut?CashInOutId={id}",
                new { });

        return response.Success;
    }
}