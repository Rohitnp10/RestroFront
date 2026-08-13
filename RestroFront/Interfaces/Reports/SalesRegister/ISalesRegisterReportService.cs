using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface ISalesRegisterReportService
{
    Task<List<SalesRegisterReportDto>> GetSalesRegisterReportAsync(
          DateTime fromDate,
        DateTime toDate,
        int branchId,
        int? outletId, string? UserId);

}
