using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Web.Helpers;
using RestaurantManagementSystem.Web.Services.Implementations;
using RestaurantManagementSystem.Web.Services.Interfaces;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;
using RestroFront.Interfaces.YearClose;
using System.Security.Claims;

namespace RestroFront.Controllers;

[AllowAnonymous]
public class AuthController : Controller
{
    private readonly IAuthService _authService;
    private readonly IHttpContextAccessor _httpContext;
    private readonly ISystemMenuService _systemMenuService;
    private readonly ILogger<AuthController> _logger;
    private readonly LicenseService _licenseService;
    private readonly IDateConversionService _dateConversionService;
    private readonly IFiscalYearService _fiscalYearService;
    public AuthController(IAuthService authService, IHttpContextAccessor httpContext, ISystemMenuService systemMenuService, ILogger<AuthController> logger, LicenseService licenseService, IDateConversionService dateConversionService, IFiscalYearService fiscalYearService)
    {
        _authService = authService;
        _httpContext = httpContext;
        _systemMenuService = systemMenuService;
        _logger = logger;
        _licenseService = licenseService;
        _dateConversionService = dateConversionService;
        _fiscalYearService = fiscalYearService;
    }

    [HttpGet]
    public async Task<IActionResult> Login()
    {
        var licenseResult = await _licenseService.ValidateLicenseAsync();
        ViewBag.License = licenseResult;
        //if (licenseResult is null || !licenseResult.IsValid)
        //{
        //    TempData["Error"] = licenseResult?.Message
        //        ?? "Unable to verify license. Please contact support.";

        //    return RedirectToAction("LicenseExpired", "License");
        //}

        ViewBag.Error = TempData["Error"];
        return View();
    }

    
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        try
        {

            var result = await _authService.Login(dto);

            if (result == null)
            {
                ViewBag.Error = "Invalid login";
                return View(dto);
            }

            try
            {
                // Pass the freshly issued token explicitly — Request.Cookies won't have it yet this request.
                var nepaliDate = await _dateConversionService.GetDateConversionAsync(DateTime.Today, result.AccessToken);

                if (nepaliDate != null && !string.IsNullOrEmpty(nepaliDate.FiscalYear))
                {
                    var rolloverCheck = await _fiscalYearService
                        .CheckFiscalYearRolloverAsync(result.BranchId, nepaliDate.FiscalYear, result.AccessToken);

                    if (rolloverCheck is { NeedsRollover: true })
                    {
                        var applied = await _fiscalYearService.ApplyFiscalYearRolloverAsync(
                            result.BranchId,
                            nepaliDate.FiscalYear,
                            $"{result.FullName}",
                            result.AccessToken);

                        if (applied)
                        {
                            TempData["FiscalYearRolloverApplied"] = true;
                            TempData["NewFiscalYear"] = nepaliDate.FiscalYear;
                            TempData["OldFiscalYear"] = rolloverCheck.ExistingFiscalYear;
                        }
                    }
                }
            }
            catch
            {
                // Rollover failing must never block login — swallow and continue
            }

            SessionHelper.SetUserSession(_httpContext, result);
            // Store JWT & Refresh Token for API calls
            CookieHelper.SetAuthenticationCookies(Response, result);

            // Sign in to MVC using Cookie Authentication
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, result.UserId),
        new Claim(ClaimTypes.Name, $"{result.FirstName} {result.LastName}"),
        new Claim(ClaimTypes.Email, result.Email),
        new Claim(ClaimTypes.Role, result.Role)
    };
            // NEW: add a claim per permission
            claims.AddRange(result.Permissions.Select(p => new Claim("permission", p)));

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return RedirectToAction("Index", "Dashboard");
        }
        catch (Exception ex)
        {

            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Login));
        }
    }
    //public async Task<IActionResult> Logout()
    //{
    //    try
    //    {
    //        await _authService.Logout();

    //        Response.Headers["Cache-Control"] =
    //            "no-cache, no-store, must-revalidate";

    //        Response.Headers["Pragma"] = "no-cache";

    //        Response.Headers["Expires"] = "0";
    //        CookieHelper.ClearAuthenticationCookies(Response);

    //        return RedirectToAction("Login");
    //    }
    //    catch (Exception)
    //    {

    //        throw;
    //    }
    //}

    public async Task<IActionResult> Logout()
    {
        try
        {
            // Revoke this device's session server-side first, so a copied/stolen
            // refresh token can't be replayed after the user has logged out.
            await _authService.Logout();

            CookieHelper.ClearAuthenticationCookies(_httpContext.HttpContext!.Response);
            _httpContext.HttpContext!.Session.Clear();

            return RedirectToAction("Login");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error Occured During Logout");
            throw;
        }
    }
}