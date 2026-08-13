using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface ISupplierService
{
    Task<PagedResult<SupplierDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<List<SupplierDto>> GetSupplierSummaryReportAsync(
   int? SupplierId,
   int BranchId);

    Task<SupplierTransactionHeadDto> GetSupplierHistoryReportAsync(
     int SupplierId,
     int BranchId,
     DateTime? FromDate,
     DateTime? ToDate);

    Task<SupplierDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(SupplierDto model);

    Task<bool> UpdateAsync(SupplierDto model);

    Task<bool> DeleteAsync(int id);
}
