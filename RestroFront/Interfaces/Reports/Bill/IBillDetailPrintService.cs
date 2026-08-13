using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface IBillDetailPrintService
{
    Task<BillDetailsPrintDto?> GetBillDetailsByIdAsync(int billId);
}
