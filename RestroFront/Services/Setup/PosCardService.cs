using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class PosCardService : IPosCardService
{
    private readonly IApiClient _apiClient;

    public PosCardService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<PosCardDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<PosCardDto>>>(
                $"PosCards/GetPosCards?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<PosCardDto>();
    }

    public async Task<PosCardDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PosCardDto>>(
                $"PosCards/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(PosCardDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "PosCards/CreatePosCard",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(PosCardDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "PosCards/UpdatePosCard",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"PosCards/DeletePosCard?PosCardId={id}",
                new { });

        return response.Success;
    }
}