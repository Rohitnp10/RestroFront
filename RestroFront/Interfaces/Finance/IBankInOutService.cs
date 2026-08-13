using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface IBankInOutService
{
    Task<PagedResult<BankInOutDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<BankInOutDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(BankInOutDto model);

    Task<bool> UpdateAsync(BankInOutDto model);

    Task<bool> DeleteAsync(int id);
}
