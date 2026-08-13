using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface ISalesSummaryReportService
{
    Task<List<SalesSummaryReportDto>> GetSalesSummaryReportAsync(
                DateTime fromDate,
        DateTime toDate,
        int branchId,
        int? outletId,
        string? orderType = null, string? UserId = null);

}
