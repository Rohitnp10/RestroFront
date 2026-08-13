using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> Login(LoginDto dto);
    Task<bool> Logout();
}