using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Bill;
using RestroFront.Models.DTOs.Common;
using static RestaurantManagementSystem.Web.Services.Implementations.BillService;

namespace RestroFront.Interfaces.Setup;

public interface IBillService
{
    Task<PagedResult<BillDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<BillDto?> GetByIdAsync(int id);
    Task<BillDto?> GetByBillNoAsync(string BillNo);

    Task<ApiResponse<BillResponseDto>> CreateAsync(BillDto model);

    Task<bool> UpdateAsync(BillDto model);

    Task<bool> DeleteAsync(int id);
    Task<ApiResponse<BillResponseDto>> SplitOrderandCreateBill(BillSplitOrderDto dto);
    Task<CbmsResponseDto?> SyncBillAsync(int billId);
    Task<PrintBillFormatResponseDto?> PrintBillFormatAsync(
        int billId, int orderId, List<int> formats);

    Task<List<BillDetailDto>> GetBilLDetailByDebtorId( int DebtorId,int BranchId);

    Task<List<BillDetailDto>> GetBillPaymentDetailByPosCardId(int PosCardId,int BranchId);

    Task<List<BillDetailDto>> GetBillPaymentDetailByEpayId(int EpayId, int BranchId);

    Task<bool> CheckIfBillPaymentDetailExistsByDebtorId(int DebtorId, int BranchId);
    Task<bool> CheckIfBillPaymentDetailExistsByPosCardId(int PosCardId, int BranchId);
    Task<bool> CheckIfBillPaymentDetailExistsByEpayId(int EpayId, int BranchId);

}
