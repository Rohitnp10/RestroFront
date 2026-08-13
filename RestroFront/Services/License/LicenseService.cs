using RestaurantManagementSystem.Application.Features.License.Dtos;
using RestroFront.Interfaces;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public interface ILicenseService
{
    Task<LicenseValidationResultDto?> ValidateLicenseAsync();
}

// NOTE: references LicenseValidationResultDto from the Application project - if the
// Web project doesn't already reference Application, either add that reference or
// duplicate a matching DTO locally in Web (same tradeoff MenuHeaderService's DTOs face).
//
// Route assumes IApiClient's configured BaseAddress already ends in ".../api/", matching
// how MenuHeaderService calls "MenuHeaders/GetMenuHeaders" against a controller routed
// "api/[controller]". Since LicenseController is explicitly routed "api/v1/LicenseCheck",
// the call here is "v1/LicenseCheck/validate". If your MenuHeaders controller is actually
// versioned too (api/v1/MenuHeaders) and MenuHeaderService's calls are just missing the
// v1 segment, adjust either one so they're consistent - as written these two controllers
// are on different versioning schemes.
public class LicenseService : ILicenseService
{
    private readonly IApiClient _apiClient;

    public LicenseService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<LicenseValidationResultDto?> ValidateLicenseAsync()
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<LicenseValidationResultDto>>(
                "LicenseCheck/validate");

        return response.Data;
    }
}
