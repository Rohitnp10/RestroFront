using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface ISalesReportService
{
    Task<List<SalesReportDto>> GetSalesReportAsync(
        DateTime fromDate,
        DateTime toDate,
        int? orderStatus = null,
        string? billingStatus = null);

}
