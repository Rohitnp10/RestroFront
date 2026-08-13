using RestroFront.Interfaces;
using RestroFront.Models.DTOs.Common;
using RestaurantManagementSystem.Application.DTOs.Printer;


public class PrintJobService : IPrintJobService
{
    private readonly IApiClient _apiClient;

    public PrintJobService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<PrintJobDto>> GetByOrderAsync(int orderId)
    {
        var response = await _apiClient.GetAsync<ApiResponse<List<PrintJobDto>>>(
            $"PrintJobs/ByOrder/{orderId}");

        return response.Success ? response.Data : new List<PrintJobDto>();
    }

    public async Task<long> ReprintAsync(long printJobId)
    {
        var response = await _apiClient.PostAsync<ApiResponse<long>>(
            $"PrintJobs/{printJobId}/Reprint",
            null);

        return response.Success ? response.Data : 0;
    }

    public async Task<List<long>> ReprintOrderAsync(int orderId)
    {
        var response = await _apiClient.PostAsync<ApiResponse<List<long>>>(
            $"PrintJobs/ReprintOrder/{orderId}",
            null);

        return response.Success ? response.Data : new List<long>();
    }

    public async Task<List<long>> PrintBillAsync(int billId, int orderId, int outletId)
    {
        var response = await _apiClient.PostAsync<ApiResponse<List<long>>>(
            $"PrintJobs/PrintBill?billid={billId}&orderId={orderId}&outletId={outletId}",
            null);

        return response.Success ? response.Data : new List<long>();
    }
}