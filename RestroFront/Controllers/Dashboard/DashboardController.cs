using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Application.DTOs.Dashboard;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Helpers;
using RestroFront.Helpers;
using RestroFront.Interfaces.Dashboard;
using RestroFront.Interfaces.Setup;
using RestroFront.Models;
using System.Diagnostics;
using System.Security.Claims;

namespace RestroFront.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ISettingService _settingService;
    private readonly IDashboardApiService _dashboardApiService;
    private readonly IStaffService _staffService;

    public DashboardController(
        IHttpContextAccessor httpContextAccessor,
        ISettingService settingService,
        IDashboardApiService dashboardApiService,
        IStaffService staffService)
    {
        _httpContextAccessor = httpContextAccessor;
        _settingService = settingService;
        _dashboardApiService = dashboardApiService;
        _staffService = staffService;
    }

    [Permission(Permissions.Dashboard.View)]
    public async Task<IActionResult> Index()
    {
        var settingIsVat = await _settingService.GetByValueAsync("IsVat");
        var settingIsMenuVatInclusive = await _settingService.GetByValueAsync("IsMenuVatInclusive");

        var branchId = SessionHelper.GetBranchId(_httpContextAccessor);
        var fromdate = DateTime.Today.AddDays(-30);
        var today = DateTime.Today;
        var currentYear = today.Year;

        var staffs = await _staffService.GetAllAsync();

        var viewModel = new DashboardViewModel();

        // Each widget loads independently — one failing call must not blank the whole dashboard
        try { viewModel.StatCards = await _dashboardApiService.GetStatCardsAsync(branchId, fromdate, today); } catch { }
        try { viewModel.MonthlySalesTrend = await _dashboardApiService.GetMonthlySalesTrendAsync(branchId, currentYear); } catch { }
        try { viewModel.TopSellingItems = await _dashboardApiService.GetTopSellingItemsAsync(branchId, fromdate, today, 5); } catch { }
        try { viewModel.SalesByPaymentMethod = await _dashboardApiService.GetSalesByPaymentMethodAsync(branchId, fromdate, today); } catch { }
        try { viewModel.SalesByCategory = await _dashboardApiService.GetSalesByCategoryAsync(branchId, fromdate, today, 5); } catch { }
        try { viewModel.CashCreditTotal = await _dashboardApiService.GetCashCredtiTotalAsync(branchId, fromdate, today); } catch { }
        try { viewModel.CurrentOrderandTableSummary = await _dashboardApiService.GetCurrentOrderandTableSummary(today, today); } catch { }
        try { viewModel.StaffCount = staffs.Items.Count(); } catch { }

        var filterCashCredtiTotal = viewModel.CashCreditTotal.FirstOrDefault();
        if(filterCashCredtiTotal is not null && viewModel.StatCards is not null)
        {
            viewModel.StatCards.CashTotal = filterCashCredtiTotal.CashTotal;
            viewModel.StatCards.CreditTotal = filterCashCredtiTotal.CreditTotal;
            viewModel.StatCards.GrandTotal = filterCashCredtiTotal.GrandTotal;
        }
        var userData = new
        {
            userId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            fullName = User.FindFirstValue(ClaimTypes.Name),
            email = User.FindFirstValue(ClaimTypes.Email),
            role = User.FindFirstValue(ClaimTypes.Role),
            branchId = SessionHelper.GetBranchId(_httpContextAccessor),
            sessionUserId = SessionHelper.GetUserId(_httpContextAccessor),
            mode="Web"
        };

        var systemSetting = new
        {
            IsVat = settingIsVat?.Value ?? "",
            IsMenuVatInclusive = settingIsMenuVatInclusive?.Value ?? ""
        };

        var dashboardConfig = new
        {
            branchId,
            year = currentYear,
            fromDate = fromdate.ToString("yyyy-MM-dd"),
            toDate = today.ToString("yyyy-MM-dd")
        };

        ViewBag.UserData = System.Text.Json.JsonSerializer.Serialize(userData);
        ViewBag.SystemSetting = System.Text.Json.JsonSerializer.Serialize(systemSetting);
        ViewBag.DashboardConfig = System.Text.Json.JsonSerializer.Serialize(dashboardConfig);

        return View(viewModel);
    }

    // ---------------- AJAX JSON proxy endpoints (used by dashboard.js on filter change) ----------------

    [HttpGet]
    public async Task<IActionResult> GetStatCards(int? branchId, DateTime fromDate, DateTime toDate)
    {
        try
        {
            var data = await _dashboardApiService.GetStatCardsAsync(branchId, fromDate, toDate);
            return Json(new { success = true, data });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetMonthlySalesTrend(int? branchId, int year)
    {
        try
        {
            var data = await _dashboardApiService.GetMonthlySalesTrendAsync(branchId, year);
            return Json(new { success = true, data });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetTopSellingItems(int? branchId, DateTime fromDate, DateTime toDate, int topN = 5)
    {
        try
        {
            var data = await _dashboardApiService.GetTopSellingItemsAsync(branchId, fromDate, toDate, topN);
            return Json(new { success = true, data });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetSalesByPaymentMethod(int? branchId, DateTime fromDate, DateTime toDate)
    {
        try
        {
            var data = await _dashboardApiService.GetSalesByPaymentMethodAsync(branchId, fromDate, toDate);
            return Json(new { success = true, data });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetSalesByCategory(int? branchId, DateTime fromDate, DateTime toDate, int topN = 5)
    {
        try
        {
            var data = await _dashboardApiService.GetSalesByCategoryAsync(branchId, fromDate, toDate, topN);
            return Json(new { success = true, data });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetCashCreditTotal(int? branchId, DateTime fromDate, DateTime toDate)
    {
        try
        {
            var data = await _dashboardApiService.GetCashCredtiTotalAsync(branchId, fromDate, toDate);
            return Json(new { success = true, data });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetCurrentOrderandTableSummary(DateTime fromDate, DateTime toDate)
    {
        try
        {
            var data = await _dashboardApiService.GetCurrentOrderandTableSummary(toDate, toDate);
            return Json(new { success = true, data });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetStaffCount(int BranchId)
    {
        try
        {
            var staff = await _staffService.GetAllAsync();
            //var filteredStaff = staff.Items.Where(x=> x.BranchId == SessionHelper.GetBranchId(_httpContextAccessor));
            var data = staff.Items.Count();
            return Json(new { success = true, data });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }


    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}