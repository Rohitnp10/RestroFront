using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Bill;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class BillService : IBillService
{
    private readonly IApiClient _apiClient;

    public BillService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<PagedResult<BillDto>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<PagedResult<BillDto>>>(
                $"Bills/GetBills?page={page}&pageSize={pageSize}&search={search}");

        return response.Data ?? new PagedResult<BillDto>();
    }

    public async Task<BillDto?> GetByIdAsync(int id)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<BillDto>>(
                $"Bills/{id}");

        return response.Data;
    }

    public async Task<BillDto?> GetByBillNoAsync(string BillNo)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<BillDto>>(
                $"Bills/GetBillByBillNo?BillNo={BillNo}");

        return response.Data;
    }

    public async Task<ApiResponse<BillResponseDto>> CreateAsync(BillDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<BillResponseDto>>(
                "Bills/CreateBill",
                model);

        return response;
    }

    public async Task<bool> UpdateAsync(BillDto model)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                "Bills/UpdateBill",
                model);

        return response.Success;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response =
            await _apiClient
            .PostAsync<ApiResponse<int>>(
                $"Bills/DeleteBill?BillId={id}",
                new { });

        return response.Success;
    }

    public async Task<ApiResponse<BillResponseDto>> SplitOrderandCreateBill(BillSplitOrderDto dto)
    {
        var response =
            await _apiClient.PostAsync<ApiResponse<BillResponseDto>>(
                "Bills/SplitOrderAndCreateBill",
                dto);

        return response;
    }

    public async Task<CbmsResponseDto?> SyncBillAsync(int billId)
    {
        var response = await _apiClient
            .PostAsync<ApiResponse<CbmsResponseDto>>(
                $"Bills/SyncBill/{billId}", null);

        return response?.Data;
    }

    public class PrintBillFormatRequestDto
    {
        public List<int> Formats { get; set; } = new();
    }

    public class PrintBillFormatResponseDto
    {
        public List<long> PrintJobIds { get; set; } = new();
    }

    public async Task<PrintBillFormatResponseDto?> PrintBillFormatAsync(
        int billId, int orderId, List<int> formats)
    {
        var request = new PrintBillFormatRequestDto { Formats = formats };

        var response = await _apiClient
            .PostAsync<ApiResponse<List<long>>>(
                $"PrintJobs/PrintBillFormat/{billId}?orderId={orderId}",
                request);

        if (response?.Data == null)
            return null;

        return new PrintBillFormatResponseDto { PrintJobIds = response.Data };
    }



    //BIlLDetailBy Debtor Id

    public async Task<List<BillDetailDto>> GetBilLDetailByDebtorId(
    int DebtorId,
    int BranchId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<List<BillDetailDto>>>(
                $"BillDetails/GetBillPaymentDetailByDebtorId?DebtorId={DebtorId}&BranchId={BranchId}");

        return response.Data ?? new List<BillDetailDto>();
    }

    public async Task<List<BillDetailDto>> GetBillPaymentDetailByPosCardId(
int PosCardId,
int BranchId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<List<BillDetailDto>>>(
                $"BillDetails/GetBillPaymentDetailByPosCardId?PosCardId={PosCardId}&BranchId={BranchId}");

        return response.Data ?? new List<BillDetailDto>();
    }

    public async Task<List<BillDetailDto>> GetBillPaymentDetailByEpayId(int EpayId,int BranchId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<List<BillDetailDto>>>(
                $"BillDetails/GetBillPaymentDetailByEpayCardId?EpayId={EpayId}&BranchId={BranchId}");

        return response.Data ?? new List<BillDetailDto>();
    }




    public async Task<bool> CheckIfBillPaymentDetailExistsByEpayId(int EpayId, int BranchId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<bool>>(
                $"BillDetails/CheckBillPaymentDetailByEpayId?EpayId={EpayId}&BranchId={BranchId}");

        return response.Data;
    }

    public async Task<bool> CheckIfBillPaymentDetailExistsByDebtorId(int DebtorId, int BranchId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<bool>>(
                $"BillDetails/CheckBillPaymentDetailByDebtorId?DebtorId={DebtorId}&BranchId={BranchId}");

        return response.Data;
    }

    public async Task<bool> CheckIfBillPaymentDetailExistsByPosCardId(int PosCardId, int BranchId)
    {
        var response =
            await _apiClient
            .GetAsync<ApiResponse<bool>>(
                $"BillDetails/CheckBillPaymentDetailByPosCardId?PosCardId={PosCardId}&BranchId={BranchId}");

        return response.Data;
    }















}