using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface IIRDTransactionRegisterReportService
{
    Task<List<IRDTransactionRegisterDto>> GetIRDTransactionRegisterReportAsync(
   int branchId,
         DateTime? fromDate,
        DateTime? toDate,
        string? fiscalYear, string? UserId);

}
