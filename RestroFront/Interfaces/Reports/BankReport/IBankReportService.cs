using RestaurantManagementSystem.Application.DTOs.Reports_Dto.Bank;
using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Common;

namespace RestroFront.Interfaces.Setup;

public interface IBankReportService
{
    Task<BankReportSummaryDto> GetBankReportAsync(
           DateTime ReportDate,
     int BranchId);

}
