using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface IBankService
{
    Task<PagedResult<BankDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<BankDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(BankDto model);

    Task<bool> UpdateAsync(BankDto model);

    Task<bool> DeleteAsync(int id);
    Task<List<BankDto>> GetAllBanksAsync(
    int? BankId,
    int BranchId);

    Task<BankTransactionSummaryDto> GetBankTransactionHistoryAsync(
        int BankId,
        int? branchId,
        DateTime? fromDate,
        DateTime? toDate);

    Task<bool> CheckBankExistsInCashInOutByBankId(int BankId, int BranchId);
    Task<bool> CheckBankExistsInBankInOutByBankId(int BankId, int BranchId);
}
