using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Common;

namespace RestroFront.Interfaces.Setup;

public interface IReceivableReceiptService
{
    Task<PagedResult<ReceivableReceiptDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<ReceivableReceiptDto?> GetByIdAsync(int id);

    Task<ApiResponse<int>> CreateAsync(ReceivableReceiptDto model);

    Task<bool> UpdateAsync(ReceivableReceiptDto model);

    Task<bool> DeleteAsync(int id);

}
