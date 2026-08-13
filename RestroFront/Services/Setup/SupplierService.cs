using Microsoft.CodeAnalysis.Operations;
using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class SupplierService : ISupplierService
{
    private readonly IApiClient _apiClient;

    public SupplierService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<SupplierDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<SupplierDto>>>(
                $"Suppliers/GetSuppliers?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<SupplierDto>();
    }
    public async Task<List<SupplierDto>> GetSupplierSummaryReportAsync(
   int? SupplierId,
   int BranchId)
    {
        try
        {
            var url =
         $"Suppliers/GetSuppliersSummaryList" +
         $"?SupplierId={SupplierId}" +
         $"&BranchId={BranchId}" ;

            var response =
                await _apiClient.GetAsync<ApiResponse<List<SupplierDto>>>(url);

            return response.Data ?? new List<SupplierDto>();

        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<SupplierTransactionHeadDto> GetSupplierHistoryReportAsync(
   int SupplierId,
   int BranchId,
   DateTime? FromDate,
   DateTime? ToDate
     )
    {
        try
        {
            var url =
     $"Suppliers/GetSupplierTransactionsHistory" +
     $"?SupplierId={SupplierId}" +
     $"&BranchId={BranchId}" +
     $"&fromDate={FromDate:yyyy-MM-dd}" +
     $"&toDate={ToDate:yyyy-MM-dd}" ;

            var response =
                await _apiClient.GetAsync<ApiResponse<SupplierTransactionHeadDto>>(url);

            return response.Data ?? new SupplierTransactionHeadDto();
        }
        catch (Exception)
        {

            throw;
        }
    }
    public async Task<SupplierDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<SupplierDto>>(
                $"Suppliers/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(SupplierDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Suppliers/CreateSupplier",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(SupplierDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Suppliers/UpdateSupplier",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"Suppliers/DeleteSupplier?SupplierId={id}",
                new { });

        return response.Success;
    }
}