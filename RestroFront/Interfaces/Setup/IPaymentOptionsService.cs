using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Setup;

namespace RestroFront.Interfaces.Setup;

public interface IPaymentOptionsService
{
    Task<PagedResult<PaymentOptionsDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<PaymentOptionsDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(PaymentOptionsDto model);

    Task<bool> UpdateAsync(PaymentOptionsDto model);

    Task<bool> DeleteAsync(int id);
}
