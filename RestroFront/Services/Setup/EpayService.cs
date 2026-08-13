using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class EpayService : IEpayService
{
    private readonly IApiClient _apiClient;

    public EpayService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<EpayDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<EpayDto>>>(
                $"Epays/GetEpays?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<EpayDto>();
    }

    public async Task<EpayDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<EpayDto>>(
                $"Epays/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(EpayDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Epays/CreateEpay",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(EpayDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Epays/UpdateEpay",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"Epays/DeleteEpay?EpayId={id}",
                new { });

        return response.Success;
    }
}