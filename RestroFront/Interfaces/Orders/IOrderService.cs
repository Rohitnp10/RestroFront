using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.Orders;
using RestroFront.Models.DTOs.Setup;

namespace RestroFront.Interfaces.Setup;

public interface IOrderService
{
    Task<PagedResult<OrdersDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<List<OrderListDto>> GetOrdersAsync(
         int branchId,
         int? ordersId = null,
         int? status = null,
         string? search = null);

    Task<List<OrderDetailResponseDto>> GetOrdersDetailByOrderId(
  int OrderId, int BranchId);

    Task<ModifyOrderDto> GetAllOrderInfoByOrderId(int OrderId);
    Task<OrdersDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(OrdersDto model);

    Task<bool> UpdateAsync(OrdersDto model);

    Task<bool> DeleteAsync(int id);
    MenuOrderUiDto BuildMenuTree(MenuHierarchyResponseDto dto);

    Task<ApiResponse<int>> SplitOrder(SplitOrderDto dto);

    Task<bool> CreateComplimentary(ComplimentaryCreateDto model);
    Task<bool> OrderCancellation(OrderCancellationDto model);
}
