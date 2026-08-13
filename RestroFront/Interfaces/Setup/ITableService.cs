using RestaurantManagementSystem.Application.DTOs.Setup;
using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Setup;

namespace RestroFront.Interfaces.Setup;

public interface ITableService
{
    Task<PagedResult<TableDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<TableDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(TableDto model);

    Task<bool> UpdateAsync(TableDto model);

    Task<bool> DeleteAsync(int id);
    Task<List<OccupiedTableOrderDto>> GetOccupiedTableOrders(
int BranchId,
int? OrderId,
string? UserId);

    Task<bool> CheckTableExistsByTableId(int TableId, int BranchId);
    Task<List<TableDto>> GetAllTablesByOutletId(int OutletId, int BranchId);
}
