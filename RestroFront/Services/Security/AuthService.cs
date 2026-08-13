using RestaurantManagementSystem.Web.Models.DTOs;
using RestaurantManagementSystem.Web.Services.Interfaces;
using RestroFront.Helpers;
using RestroFront.Interfaces;
using RestroFront.Models.DTOs.Common;

namespace RestaurantManagementSystem.Web.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IApiClient _api;
    private readonly IHttpContextAccessor _httpContext;

    public AuthService(IApiClient api, IHttpContextAccessor httpContext)
    {
        _api = api;
        _httpContext = httpContext;
    }

    public async Task<AuthResponseDto?> Login(LoginDto dto)
    {
        var result = await _api.PostAsync<ApiResponse<AuthResponseDto>>("auth/login", dto);
        return result.Data;
    }

    public async Task<bool> Logout()
    {
        try
        {
            var refreshToken =
                CookieHelper.GetRefreshToken(_httpContext.HttpContext!.Request);

            var result = await _api.PostAsync<ApiResponse<string>>(
                "auth/logout",
                new RefreshTokenRequestDto { RefreshToken = refreshToken ?? "" });

            if (result.Success)
            {
                _httpContext.HttpContext!.Session.Clear();
                return true;
            }

            return false;
        }
        catch (Exception)
        {
            return false;
        }
    }
}