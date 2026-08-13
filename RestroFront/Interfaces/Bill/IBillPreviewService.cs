using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Bill;

public interface IBillPreviewService
{
    Task<BillPreviewDto?> GetPreviewAsync(int orderId);
}