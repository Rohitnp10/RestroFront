using RestaurantManagementSystem.Domain.Entities.SalesReturn;
using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Common;

namespace RestroFront.Interfaces.Setup;

public interface ISalesReturnService
{
    Task<PagedResult<SalesReturnDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<SalesReturnDto?> GetByIdAsync(int id);
    Task<SalesReturnDto?> GetByBillIdAsync(int BillId);
    Task<List<SalesReturnDetailDto?>> GetSalesReturnBySaleReturnId(int SaleReturnId,int BranchId);

    //Task<bool> CreateAsync(SalesReturnDto model);
    Task<ApiResponse<BillResponseDto>> CreateAsync(SalesReturnDto model);
    Task<ApiResponse<BillResponseDto>> UpdateAsync(SalesReturnDto model);

    Task<bool> DeleteAsync(int id);

    Task<BillResponseDto?> SyncSalesReturnAsync(int salesReturnId);

    Task<SalesReturnListResultDto> GetAllAsync(
    DateTime? fromDate = null,
    DateTime? toDate = null,
    int? branchId = null,
    int? userId = null,
    bool? isIrdSync = null,
    int? billId = null,
    string? billNo = null,
    string? salesReturnNumber = null,
    string? createdBy = null,
    int pageNumber = 1,
    int pageSize = 50);
}
