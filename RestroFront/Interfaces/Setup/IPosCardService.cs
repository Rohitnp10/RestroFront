using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface IPosCardService
{
    Task<PagedResult<PosCardDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<PosCardDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(PosCardDto model);

    Task<bool> UpdateAsync(PosCardDto model);

    Task<bool> DeleteAsync(int id);
}
