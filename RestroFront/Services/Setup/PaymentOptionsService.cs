using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.Setup;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class PaymentOptionservice : IPaymentOptionsService
{
    private readonly IApiClient _apiClient;

    public PaymentOptionservice(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<PaymentOptionsDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<PaymentOptionsDto>>>(
                $"PaymentOptions/GetPaymentOptions?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<PaymentOptionsDto>();
    }

    public async Task<PaymentOptionsDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PaymentOptionsDto>>(
                $"PaymentOptions/{id}");

        return response.Data;
    }

    public async Task<bool> CreateAsync(PaymentOptionsDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "PaymentOptions/CreatePaymentOptions",
                model);

        return response.Success;
    }

    public async Task<bool> UpdateAsync(PaymentOptionsDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "PaymentOptions/UpdatePaymentOptions",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"PaymentOptions/DeletePaymentOptions?PaymentOptionsId={id}",
                new { });

        return response.Success;
    }
}