using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Setup;

namespace RestroFront.Interfaces.Setup;

public interface IDebtorService
{
    Task<PagedResult<DebtorDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<DebtorDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(DebtorDto model);

    Task<bool> UpdateAsync(DebtorDto model);

    Task<bool> DeleteAsync(int id);

    Task<List<DebtorBalanceDto>> GetDebtorBalanceAsync(
        int? debtorId,
        int? branchId,
        int? paymentOptionId);

    Task<List<DebtorTransactionHistoryDto>> GetDebtorTransactionHistoryAsync(
        int debtorId,
        int? branchId,
        DateTime? fromDate,
        DateTime? toDate,
        int? paymentOptionId);
}
