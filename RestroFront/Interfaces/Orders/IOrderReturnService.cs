using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Orders;

namespace RestroFront.Interfaces.Setup;

public interface IOrderReturnService
{
    Task<PagedResult<OrderReturnDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<OrderReturnDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(OrderReturnDto model);

    Task<bool> UpdateAsync(OrderReturnDto model);

    Task<bool> DeleteAsync(int id);
}
