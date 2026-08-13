using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Common;

namespace RestroFront.Interfaces.Setup;

public interface IAdvanceReceiptService
{
    Task<PagedResult<AdvanceReceiptDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<AdvanceReceiptDto?> GetByIdAsync(int id);

    Task<ApiResponse<int>> CreateAsync(AdvanceReceiptDto model);

    Task<bool> UpdateAsync(AdvanceReceiptDto model);

    Task<bool> DeleteAsync(int id);
    Task<List<AdvanceReceiptDto>?> GetAllByDebtorId(int DebtorId, int BranchId);
    Task<bool> CheckIfAdvanceReceiptExistsByDebtorId(int DebtorId, int BranchId);

}
