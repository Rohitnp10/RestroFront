using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface IDateConversionService
{
    Task<DateConversionDto?> GetDateConversionAsync(DateTime adDate);
    Task<DateConversionDto?> GetDateConversionAsync(DateTime date, string? overrideToken = null);

}
