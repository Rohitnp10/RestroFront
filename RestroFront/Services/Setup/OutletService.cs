using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.Setup;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class OutletService : IOutletService
{
    private readonly IApiClient _apiClient;

    public OutletService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<OutletDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<OutletDto>>>(
                $"Outlets/GetOutlets?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<OutletDto>();
    }

    public async Task<OutletDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<OutletDto>>(
                $"Outlets/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(OutletDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Outlets/CreateOutlet",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(OutletDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Outlets/UpdateOutlet",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"Outlets/DeleteOutlet?OutletId={id}",
                new { });

        return response.Success;
    }
}