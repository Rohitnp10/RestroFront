using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class SupplierPurchaseService : ISupplierPurchaseService
{
    private readonly IApiClient _apiClient;

    public SupplierPurchaseService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<SupplierPurchaseDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<SupplierPurchaseDto>>>(
                $"SupplierPurchases/GetSupplierPurchases?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<SupplierPurchaseDto>();
    }

    public async Task<SupplierPurchaseDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<SupplierPurchaseDto>>(
                $"SupplierPurchases/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(SupplierPurchaseDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "SupplierPurchases/CreateSupplierPurchase",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(SupplierPurchaseDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "SupplierPurchases/UpdateSupplierPurchase",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"SupplierPurchases/DeleteSupplierPurchase?SupplierPurchaseId={id}",
                new { });

        return response.Success;
    }
}