using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface IItemSaleSummaryReportService
{
    Task<List<ItemSaleSummaryReportDto>> GetItemSaleSummaryReportAsync(
       DateTime fromDate,
        DateTime toDate,
        int branchId,
        int? menuHeaderId,
        int? outletId, string? UserId);

}
