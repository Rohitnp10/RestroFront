using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.Bill;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class BillInfoService : IBillInfoService
{
    private readonly IApiClient _apiClient;

    public BillInfoService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }
    public async Task<List<BillDto>> GetBillInfoAsync(
       DateTime? fromDate,
       DateTime? toDate,
       int? billId = null,
       string? UserId = null,
       string? BillNo = null,
        int? IsIrdSync = null)
    {
        var url =
            $"BillInfos/GetBillInfo" +
            $"?fromDate={fromDate:yyyy-MM-dd}" +
            $"&toDate={toDate:yyyy-MM-dd}" +
            $"&UserId={UserId}";

        if (billId.HasValue)
        {
            url += $"&billId={billId.Value}";
        }

        if (!string.IsNullOrEmpty(BillNo))
        {
            url += $"&BillNo={BillNo}";
        }

        if (IsIrdSync is not null)
        {
            url += $"&IsIrdSync={IsIrdSync}";
        }

        var response =
            await _apiClient.GetAsync<ApiResponse<List<BillDto>>>(url);

        return response.Data ?? new List<BillDto>();
    }


}