using DocumentFormat.OpenXml.Wordprocessing;
using RestaurantManagementSystem.Application.DTOs.Setup;
using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Bill;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.Setup;
using static RestaurantManagementSystem.Web.Common.Permissions;


namespace RestaurantManagementSystem.Web.Services.Implementations;

public class TableService : ITableService
{
    private readonly IApiClient _apiClient;

    public TableService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<TableDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<TableDto>>>(
                $"Tables/GetTables?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<TableDto>();
    }

    public async Task<TableDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<TableDto>>(
                $"Tables/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(TableDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Tables/CreateTable",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(TableDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Tables/UpdateTable",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"Tables/DeleteTable?TableId={id}",
                new { });

        return response.Success;
    }
    public async Task<List<OccupiedTableOrderDto>> GetOccupiedTableOrders(
int BranchId,
int? OrderId,
string? UserId)
    {
        var response =
          await _apiClient
          .GetAsync<ApiResponse<List<OccupiedTableOrderDto>>>(
              $"Tables/GetTables?BranchId={BranchId}&OrderId={OrderId}&UserId={UserId}");

        return response.Data ?? new List<OccupiedTableOrderDto>();

    }


    public async Task<List<TableDto>> GetAllTablesByOutletId(int OutletId, int BranchId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<List<TableDto>>>(
                $"Tables/GetAllTablesByOutletId?OutletId={OutletId}&BranchId={BranchId}");

        return response.Data ?? new List<TableDto>();
    }

    public async Task<bool> CheckTableExistsByTableId(int TableId, int BranchId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<bool>>(
                $"Orders/CheckTableExistsByTableId?TableId={TableId}&BranchId={BranchId}");

        return response.Data;
    }


}