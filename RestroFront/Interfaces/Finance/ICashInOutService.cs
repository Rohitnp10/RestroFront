using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface ICashInOutService
{
    Task<PagedResult<CashInOutDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<CashInOutDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(CashInOutDto model);

    Task<bool> UpdateAsync(CashInOutDto model);

    Task<bool> DeleteAsync(int id);
}
