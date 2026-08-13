using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface IOpeningBalanceService
{
    Task<PagedResult<OpeningBalanceDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<OpeningBalanceDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(OpeningBalanceDto model);

    Task<bool> UpdateAsync(OpeningBalanceDto model);

    Task<bool> DeleteAsync(int id);
}
