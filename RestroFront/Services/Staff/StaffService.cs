using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class StaffService : IStaffService
{
    private readonly IApiClient _apiClient;

    public StaffService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<StaffDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<StaffDto>>>(
                $"Staffs/GetStaffs?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<StaffDto>();
    }

    public async Task<StaffDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<StaffDto>>(
                $"Staffs/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(StaffDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Staffs/CreateStaff",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(StaffDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Staffs/UpdateStaff",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"Staffs/DeleteStaff?StaffId={id}",
                new { });

        return response.Success;
    }
}