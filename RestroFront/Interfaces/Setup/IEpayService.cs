using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface IEpayService
{
    Task<PagedResult<EpayDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<EpayDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(EpayDto model);

    Task<bool> UpdateAsync(EpayDto model);

    Task<bool> DeleteAsync(int id);
}
