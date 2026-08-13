using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Setup;

namespace RestroFront.Interfaces.Setup;

public interface ISettingService
{
    Task<PagedResult<SettingDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<SettingDto?> GetByIdAsync(int id);
    Task<SettingDto?> GetByValueAsync(string Value);
    Task<bool> CreateAsync(SettingDto model);

    Task<bool> UpdateAsync(SettingDto model);

    Task<bool> DeleteAsync(int id);
    Task<bool> CheckDuplicateAsync(
        string tableName,
        string columnName1, string value1,
        string? columnName2 = null, string? value2 = null,
        string? columnName3 = null, string? value3 = null,
        string? idColumnName = null, int? excludeId = null);
}
