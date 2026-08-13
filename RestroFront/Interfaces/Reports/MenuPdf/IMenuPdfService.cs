using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Interfaces.Setup;

public interface IMenuPdfService
{
    Task<List<MenuHeaderPdfDto>> GetMenuPdfAsync();

}
