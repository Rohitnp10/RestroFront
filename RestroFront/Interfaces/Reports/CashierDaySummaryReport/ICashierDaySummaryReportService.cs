using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Common;

namespace RestroFront.Interfaces.Setup;

public interface ICashierDaySummaryReportService
{
    Task<CashierDaySummaryReportDto> GetCashierDaySummaryReportAsync(
           DateTime ReportDate,
     int BranchId,
     int? OutletId);

}
