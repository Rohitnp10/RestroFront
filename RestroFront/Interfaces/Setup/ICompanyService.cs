using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Setup;

namespace RestroFront.Interfaces.Setup;

public interface ICompanyService
{
    Task<PagedResult<CompanyDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<CompanyDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(CompanyViewModel model);

    Task<bool> UpdateAsync(CompanyViewModel model);

    Task<bool> DeleteAsync(int id);
}
