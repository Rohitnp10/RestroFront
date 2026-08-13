using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.Setup;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class SettingService : ISettingService
{
    private readonly IApiClient _apiClient;

    public SettingService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<SettingDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<SettingDto>>>(
                $"Settings/GetSettings?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<SettingDto>();
    }

    
    
    public async Task<SettingDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<SettingDto>>(
                $"Settings/{id}");

        return response.Data;
    }



    public async Task<SettingDto?> GetByValueAsync(string Value)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<SettingDto>>(
                $"Settings/GetSettingByValue?Value={Value}");

        return response.Data;
    }



    public async Task<bool> CreateAsync(SettingDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Settings/CreateSetting",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(SettingDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Settings/UpdateSetting",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"Settings/DeleteSetting?SettingId={id}",
                new { });

        return response.Success;
    }

    public async Task<bool> CheckDuplicateAsync(
    string tableName,
    string columnName1, string value1,
    string? columnName2 = null, string? value2 = null,
    string? columnName3 = null, string? value3 = null,
    string? idColumnName = null, int? excludeId = null)
    {
        var body = new
        {
            TableName = tableName,
            ColumnName1 = columnName1,
            Value1 = value1,
            ColumnName2 = columnName2,
            Value2 = value2,
            ColumnName3 = columnName3,
            Value3 = value3,
            IdColumnName = idColumnName,
            ExcludeId = excludeId
        };

        var response = await _apiClient.PostAsync<ApiResponse<bool>>(
            "Settings/check-duplicate", body);

        return response is { Success: true } && response.Data;
    }

}