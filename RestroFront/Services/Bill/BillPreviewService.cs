using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Bill;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class BillPreviewService : IBillPreviewService
{
    private readonly IApiClient _apiClient;

    public BillPreviewService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<BillPreviewDto?> GetPreviewAsync(int orderId)
    {
        var response = await _apiClient.GetAsync<ApiResponse<BillPreviewDto>>($"BillPreview/{orderId}");
        return response?.Data;
    }
}