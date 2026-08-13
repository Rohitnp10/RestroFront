using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using RestaurantManagementSystem.Web.Models.DTOs;
using RestroFront.Helpers;
using RestroFront.Interfaces;
using RestroFront.Models.DTOs.Common;
using System.Security.Claims;

namespace RestroFront.Middleware;

public class JwtCookieReauthMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<JwtCookieReauthMiddleware> _logger;

    public JwtCookieReauthMiddleware(RequestDelegate next, ILogger<JwtCookieReauthMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IApiClient apiClient)
    {
        // Only kick in if the MVC cookie-auth ticket is missing/invalid,
        // but we still have raw JWT cookies to work with.
        if (context.User.Identity?.IsAuthenticated != true)
        {
            var refreshToken = CookieHelper.GetRefreshToken(context.Request);

            if (!string.IsNullOrWhiteSpace(refreshToken))
            {
                _logger.LogWarning(
                    "MVC identity cookie missing/invalid for {Path} while a refresh token cookie is present. " +
                    "Attempting to silently rebuild the session instead of forcing re-login.",
                    context.Request.Path);

                try
                {
                    var refreshed = await apiClient.PostAsync<ApiResponse<AuthResponseDto>>(
                        "auth/refresh-token",
                        new RefreshTokenRequestDto { RefreshToken = refreshToken });

                    if (refreshed?.Success == true && refreshed.Data != null)
                    {
                        CookieHelper.SetAuthenticationCookies(context.Response, refreshed.Data);

                        var claims = new List<Claim>
                        {
                            new(ClaimTypes.NameIdentifier, refreshed.Data.UserId),
                            new(ClaimTypes.Name, $"{refreshed.Data.FirstName} {refreshed.Data.LastName}"),
                            new(ClaimTypes.Email, refreshed.Data.Email),
                            new(ClaimTypes.Role, refreshed.Data.Role)
                        };
                        claims.AddRange(refreshed.Data.Permissions.Select(p => new Claim("permission", p)));

                        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        var principal = new ClaimsPrincipal(identity);

                        // Update context.User NOW so the Authorization middleware
                        // (which runs right after this) sees an authenticated user
                        // on this very request, not just future ones.
                        context.User = principal;

                        await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                        _logger.LogInformation(
                            "Session silently restored for user {UserId} without forcing a fresh login.",
                            refreshed.Data.UserId);
                    }
                    else
                    {
                        _logger.LogInformation("Refresh token is invalid or expired — user must log in again.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to silently restore session from refresh token.");
                }
            }
        }

        await _next(context);
    }
}