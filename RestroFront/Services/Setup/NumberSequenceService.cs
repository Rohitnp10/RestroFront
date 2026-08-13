using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class NumberSequenceService : INumberSequenceService
{
    private readonly IApiClient _apiClient;

    public NumberSequenceService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<NumberSequenceDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<NumberSequenceDto>>>(
                $"NumberSequences/GetNumberSequences?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<NumberSequenceDto>();
    }

    public async Task<NumberSequenceDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<NumberSequenceDto>>(
                $"NumberSequences/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(NumberSequenceDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "NumberSequences/CreateNumberSequence",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(NumberSequenceDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "NumberSequences/UpdateNumberSequence",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"NumberSequences/DeleteNumberSequence?NumberSequenceId={id}",
                new { });

        return response.Success;
    }

    public async Task<NumberSequenceDto?> GetBySequenceTypeAsync(SequenceType sequenceType)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<NumberSequenceDto>>(
                $"NumberSequences/GetBySequenceType?sequenceType={sequenceType}");

        return response.Data;
    }

    public async Task<NumberSequenceDto?> GetByPrefixAsync(string prefix)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<NumberSequenceDto>>(
                $"NumberSequences/GetBySequencePrefix?prefix={prefix}");
        return response.Data;
    }


}