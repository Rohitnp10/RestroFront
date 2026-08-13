using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface IItemCancellationReportService
{
    Task<List<ItemCancellationReportDto>> GetItemCancellationReportAsync(
     DateTime? fromDate,
     DateTime? toDate,
     int branchId,
     int? outletId,
     string? UserId);

}
