using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Common;

namespace RestroFront.Interfaces.Setup;

public interface IDailySalesReportService
{
    Task<DailySalesReportDto> GetDailySalesReportAsync(
           DateTime ReportDate,
     int BranchId,
     int? OutletId,
     string? UserId);

}
