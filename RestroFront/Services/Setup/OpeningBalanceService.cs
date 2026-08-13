using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class OpeningBalanceService : IOpeningBalanceService
{
    private readonly IApiClient _apiClient;

    public OpeningBalanceService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<OpeningBalanceDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<OpeningBalanceDto>>>(
                $"OpeningBalances/GetOpeningBalances?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<OpeningBalanceDto>();
    }

    public async Task<OpeningBalanceDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<OpeningBalanceDto>>(
                $"OpeningBalances/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(OpeningBalanceDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "OpeningBalances/CreateOpeningBalance",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(OpeningBalanceDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "OpeningBalances/UpdateOpeningBalance",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"OpeningBalances/DeleteOpeningBalance?OpeningBalanceId={id}",
                new { });

        return response.Success;
    }
}