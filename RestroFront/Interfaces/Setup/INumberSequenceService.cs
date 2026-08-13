using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface INumberSequenceService
{
    Task<PagedResult<NumberSequenceDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<NumberSequenceDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(NumberSequenceDto model);

    Task<bool> UpdateAsync(NumberSequenceDto model);

    Task<bool> DeleteAsync(int id);
    Task<NumberSequenceDto?> GetBySequenceTypeAsync(SequenceType sequenceType);
    Task<NumberSequenceDto?> GetByPrefixAsync(string prefix);


}
