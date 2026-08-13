using RestaurantManagementSystem.Domain.Entities.SalesReturn;
using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class SalesReturnDetailService : ISalesReturnDetailService
{
    private readonly IApiClient _apiClient;

    public SalesReturnDetailService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<SalesReturnDetailDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<SalesReturnDetailDto>>>(
                $"SalesReturnDetails/GetSalesReturnDetails?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<SalesReturnDetailDto>();
    }

    public async Task<SalesReturnDetailDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<SalesReturnDetailDto>>(
                $"SalesReturnDetails/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(SalesReturnDetailDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "SalesReturnDetails/CreateSalesReturnDetail",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(SalesReturnDetailDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "SalesReturnDetails/UpdateSalesReturnDetail",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"SalesReturnDetails/DeleteSalesReturnDetail?SalesReturnDetailId={id}",
                new { });

        return response.Success;
    }
}