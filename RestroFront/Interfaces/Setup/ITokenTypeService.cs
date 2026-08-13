using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface ITokenTypeService
{
    Task<PagedResult<TokenTypeDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<TokenTypeDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(TokenTypeDto model);

    Task<bool> UpdateAsync(TokenTypeDto model);

    Task<bool> DeleteAsync(int id);
}
