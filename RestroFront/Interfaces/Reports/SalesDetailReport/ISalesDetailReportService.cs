using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface ISalesDetailReportService
{
    Task<List<SalesDetailReportDto>> GetSalesDetailReportAsync(
  DateTime fromDate,
        DateTime toDate,
        int branchId,
        int? outletId,
        string? orderType,
        int? menuId, string? UserId);

}
