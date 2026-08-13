using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.Setup;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class CompanyService : ICompanyService
{
    private readonly IApiClient _apiClient;

    public CompanyService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<CompanyDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<CompanyDto>>>(
                $"Companys/GetCompanys?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<CompanyDto>();
    }

    public async Task<CompanyDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<CompanyDto>>(
                $"Companys/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(CompanyViewModel model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Companys/CreateCompany",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(CompanyViewModel model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Companys/UpdateCompany",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"Companys/DeleteCompany?CompanyId={id}",
                new { });

        return response.Success;
    }
}