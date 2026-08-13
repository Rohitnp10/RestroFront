using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface IStaffService
{
    Task<PagedResult<StaffDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<StaffDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(StaffDto model);

    Task<bool> UpdateAsync(StaffDto model);

    Task<bool> DeleteAsync(int id);
}
