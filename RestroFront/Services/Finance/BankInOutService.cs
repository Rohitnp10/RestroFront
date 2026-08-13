using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class BankInOutService : IBankInOutService
{
    private readonly IApiClient _apiClient;

    public BankInOutService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<BankInOutDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<BankInOutDto>>>(
                $"BankInOuts/GetBankInOuts?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<BankInOutDto>();
    }

    public async Task<BankInOutDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<BankInOutDto>>(
                $"BankInOuts/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(BankInOutDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "BankInOuts/CreateBankInOut",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(BankInOutDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "BankInOuts/UpdateBankInOut",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"BankInOuts/DeleteBankInOut?BankInOutId={id}",
                new { });

        return response.Success;
    }
}