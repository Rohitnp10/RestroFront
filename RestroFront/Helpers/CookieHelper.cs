using RestaurantManagementSystem.Web.Models.DTOs;

namespace RestroFront.Helpers;

public static class CookieHelper
{
    public static void SetAuthenticationCookies(
        HttpResponse response,
        AuthResponseDto user)
    {
        var options = new CookieOptions
        {
            HttpOnly = true,
            Secure = false,
            SameSite = SameSiteMode.Lax,
            IsEssential = true,
            Expires = DateTimeOffset.UtcNow.AddMonths(1)
        };

        response.Cookies.Append(
            "AccessToken",
            user.AccessToken,
            options);

        response.Cookies.Append(
            "RefreshToken",
            user.RefreshToken,
            options);
    }

    public static string? GetAccessToken(HttpRequest request)
    {
        request.Cookies.TryGetValue(
            "AccessToken",
            out var token);

        return token;
    }

    public static string? GetRefreshToken(HttpRequest request)
    {
        request.Cookies.TryGetValue(
            "RefreshToken",
            out var token);

        return token;
    }

    public static void ClearAuthenticationCookies(
        HttpResponse response)
    {
        response.Cookies.Delete("AccessToken");
        response.Cookies.Delete("RefreshToken");
    }
}