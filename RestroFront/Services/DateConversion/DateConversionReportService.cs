using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class DateConversionService : IDateConversionService
{
    private readonly IApiClient _apiClient;

    public DateConversionService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<DateConversionDto?> GetDateConversionAsync(DateTime adDate)
    {
        var url =
            $"DateConversions/GetDateConversions" +
            $"?adDate={adDate:yyyy-MM-dd}";

        var response =
            await _apiClient.GetAsync<ApiResponse<DateConversionDto>>(url);

        return response.Data ?? new DateConversionDto();
    }

    public async Task<DateConversionDto?> GetDateConversionAsync(DateTime date, string? overrideToken = null)
    {
        var url =
           $"DateConversions/GetDateConversions" +
           $"?adDate={date:yyyy-MM-dd}";

        var response = overrideToken != null
            ? await _apiClient.GetAsync<ApiResponse<DateConversionDto>>(url, overrideToken)
            : await _apiClient.GetAsync<ApiResponse<DateConversionDto>>(url);

        return response?.Data;
    }
}