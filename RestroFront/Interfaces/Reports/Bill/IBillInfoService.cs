using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Bill;

namespace RestroFront.Interfaces.Setup;

public interface IBillInfoService
{
    Task<List<BillDto>> GetBillInfoAsync(
        DateTime? fromDate,
        DateTime? toDate,
        int? billId = null,
        string? UserId=null,
        string? BillNo = null,
        int? IsIrdSync = null
        );

}
