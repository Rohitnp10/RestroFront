using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class BillDetailPrintService : IBillDetailPrintService
{
    private readonly IApiClient _apiClient;

    public BillDetailPrintService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

   
    public async Task<BillDetailsPrintDto?> GetBillDetailsByIdAsync(int billId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<BillDetailsPrintDto>>(
                $"BillDetailPrints/GetBillDetailPrint?BillId={billId}");

        return response.Data;
    }

  
}