using RestaurantManagementSystem.Domain.Entities.SalesReturn;
using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Bill;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class SalesReturnService : ISalesReturnService
{
    private readonly IApiClient _apiClient;

    public SalesReturnService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<SalesReturnDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<SalesReturnDto>>>(
                $"SalesReturn/GetSalesReturn?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<SalesReturnDto>();
    }


    public async Task<SalesReturnListResultDto> GetAllAsync(
    DateTime? fromDate = null,
    DateTime? toDate = null,
    int? branchId = null,
    int? userId = null,
    bool? isIrdSync = null,
    int? billId = null,
    string? billNo = null,
    string? salesReturnNumber = null,
    string? createdBy = null,
    int pageNumber = 1,
    int pageSize = 50)
    {
        var query = new List<string>
    {
        $"pageNumber={pageNumber}",
        $"pageSize={pageSize}"
    };

        if (fromDate.HasValue)
            query.Add($"fromDate={Uri.EscapeDataString(fromDate.Value.ToString("yyyy-MM-dd"))}");

        if (toDate.HasValue)
            query.Add($"toDate={Uri.EscapeDataString(toDate.Value.ToString("yyyy-MM-dd"))}");

        if (branchId.HasValue)
            query.Add($"branchId={branchId.Value}");

        if (userId.HasValue)
            query.Add($"userId={userId.Value}");

        if (isIrdSync.HasValue)
            query.Add($"isIrdSync={isIrdSync.Value}");

        if (billId.HasValue)
            query.Add($"billId={billId.Value}");

        if (!string.IsNullOrWhiteSpace(billNo))
            query.Add($"billNo={Uri.EscapeDataString(billNo)}");

        if (!string.IsNullOrWhiteSpace(salesReturnNumber))
            query.Add($"salesReturnNumber={Uri.EscapeDataString(salesReturnNumber)}");

        if (!string.IsNullOrWhiteSpace(createdBy))
            query.Add($"createdBy={Uri.EscapeDataString(createdBy)}");

        var response = await _apiClient.GetAsync<
            ApiResponse<SalesReturnListResultDto>
        >(
            $"SalesReturn/GetSalesReturns?{string.Join("&", query)}"
        );

        return response.Data ?? new SalesReturnListResultDto();
    }


    public async Task<SalesReturnDto?> GetByIdAsync(int id)
    {
        var response = await _apiClient.GetAsync<ApiResponse<SalesReturnDto>>(
            $"SalesReturn/GetSalesReturnById?SalesReturnId={id}");

        return response.Data;
    }

    public async Task<SalesReturnDto?> GetByBillIdAsync(int BillId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<SalesReturnDto>>(
                $"SalesReturn/GetSalesReturnByBillId?BillId={BillId}");

        return response.Data;
    }

    public async Task<List<SalesReturnDetailDto?>> GetSalesReturnBySaleReturnId(int SaleReturnId, int BranchId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<List<SalesReturnDetailDto>>>(
                $"SalesReturn/GetSalesReturnBySaleReturnId?SalesReturnId={SaleReturnId}&BranchId={BranchId}");

        return response.Data ?? new List<SalesReturnDetailDto>();

    }

    //public async Task<bool> CreateAsync(SalesReturnDto model)
    //{
    //    var response =
    //        await _apiClient
    //        .PostAsync<ApiResponse<int>>(
    //            "SalesReturn/CreateSalesReturn",
    //            model);

    //    return response.Success;
    //}

    public async Task<ApiResponse<BillResponseDto>> CreateAsync(SalesReturnDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<BillResponseDto>>(
                "SalesReturn/CreateSalesReturn",
                model);

        return response;
    }

    public async Task<ApiResponse<BillResponseDto>> UpdateAsync(SalesReturnDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<BillResponseDto>>(
                "SalesReturn/UpdateSalesReturn",
                model);

        return response;
    }

 
    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"SalesReturns/DeleteSalesReturn?SalesReturnId={id}",
                new { });

        return response.Success;
    }

    public async Task<BillResponseDto?> SyncSalesReturnAsync(int salesReturnId)
    {
        var response = await _apiClient
            .PostAsync<ApiResponse<BillResponseDto>>(
                $"SalesReturn/SyncSalesReturn/{salesReturnId}", null);

        return response?.Data;
    }
}