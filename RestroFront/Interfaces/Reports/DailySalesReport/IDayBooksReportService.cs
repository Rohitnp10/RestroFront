using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Common;

namespace RestroFront.Interfaces.Setup;

public interface IDayBooksReportService
{
    Task<DayBookReportDto> GetDayBooksReportAsync(
           DateTime ReportDate,
     int BranchId);

}
