using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class TokenTypeService : ITokenTypeService
{
    private readonly IApiClient _apiClient;

    public TokenTypeService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<TokenTypeDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<TokenTypeDto>>>(
                $"TokenTypes/GetTokenTypes?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<TokenTypeDto>();
    }

    public async Task<TokenTypeDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<TokenTypeDto>>(
                $"TokenTypes/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(TokenTypeDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "TokenTypes/CreateTokenType",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(TokenTypeDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "TokenTypes/UpdateTokenType",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"TokenTypes/DeleteTokenType?TokenTypeId={id}",
                new { });

        return response.Success;
    }
}