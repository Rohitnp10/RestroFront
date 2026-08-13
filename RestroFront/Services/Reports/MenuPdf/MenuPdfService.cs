using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class MenuPdfService : IMenuPdfService
{
    private readonly IApiClient _apiClient;

    public MenuPdfService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<MenuHeaderPdfDto>> GetMenuPdfAsync()
    {
        var url = $"MenuPdfs/GetMenuPdfs";

        var response =
            await _apiClient.GetAsync<ApiResponse<List<MenuHeaderPdfDto>>>(url);

        return response.Data ?? new List<MenuHeaderPdfDto>();
    }
}