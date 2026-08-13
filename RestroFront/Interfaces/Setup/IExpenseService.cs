using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface IExpenseService
{
    Task<PagedResult<ExpenseDto>> GetAllAsync(
       int page = 1,
       int pageSize = 10,
       string? search = null);

    Task<ExpenseDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(ExpenseDto model);

    Task<bool> UpdateAsync(ExpenseDto model);

    Task<bool> DeleteAsync(int id);
}
