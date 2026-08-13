using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Setup;
using RestroFront.Models.ViewModels.Orders;

namespace RestroFront.Interfaces.Setup;

public interface IOrderDetailService
{
    Task<PagedResult<OrdersDetailDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<OrdersDetailDto?> GetByIdAsync(int id);
    //Task<List<OrdersDetailDto?>> GetByOrderIdAsync(int OrderId);

    Task<bool> CreateAsync(OrdersDetailDto model);

    Task<bool> UpdateAsync(OrdersDetailDto model);

    Task<bool> DeleteAsync(int id);
}
