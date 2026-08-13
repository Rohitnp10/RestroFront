using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Helpers;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class MenuVariationController : Controller
{
    private readonly IMenuVariationService _service;
    private readonly IMenuService _menu;
    private readonly IMenuHeaderService _menuHeader;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ISettingService _settingService;
    public MenuVariationController(
        IMenuVariationService service, IMenuService menu, IMenuHeaderService menuHeader, IHttpContextAccessor httpContextAccessor, ISettingService settingService)
    {
        _service = service;
        _menu = menu;
        _menuHeader = menuHeader;
        _httpContextAccessor = httpContextAccessor;
        _settingService = settingService;
    }

    [Permission(Permissions.MenuVariation.View)]

    public async Task<IActionResult> Index(
        int page = 1,
        string? search = null)
    {
        var result =
            await _service.GetAllAsync(
                page,
                10,
                search);

        return View(result);
    }


    [Permission(Permissions.MenuVariation.Create)]
    public IActionResult Create()
    {
        return View();
    }


    [Permission(Permissions.MenuVariation.Create)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        MenuVariationDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }


        // Check If Name value Already Exists
        var duplicateCheck = await _settingService.CheckDuplicateAsync(
            tableName: "MenuVariation",
            columnName1: "MenuVariationId",
            value1: model.Name);

        if (duplicateCheck)
        {
            return Json(new { success = false, message = $"MenuVariation {model.Name} Already Exists" });
        }

        var result =
            await _service.CreateAsync(model);

        if (!result)
        {
            TempData["Error"] =
                "Failed to create menu header.";

            return View(model);
        }

        TempData["Success"] =
            "Menu Header created successfully.";

        return Json(new { success = true, message = $"MenuVariation {model.Name} Created Successfully" });
    }


    [Permission(Permissions.MenuVariation.Edit)]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var data =
           await _service.GetByIdAsync(id);

            if (data == null)
            {
                return NotFound();
            }

            return View(data);
        }
        catch (Exception)
        {

            throw;
        }
    }


    [Permission(Permissions.MenuVariation.Edit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        MenuVariationDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Check If Name value Already Exists
        var duplicateCheck = await _settingService.CheckDuplicateAsync(
            tableName: "MenuVariation",
            columnName1: "MenuVariationId",
            value1: model.Name,
            idColumnName: "MenuVariationId",
            excludeId: model.MenuVariationId);

        if (duplicateCheck)
        {
            return Json(new { success = false, message = $"MenuVariation {model.Name} Already Exists" });
        }

        var result = await _service.UpdateAsync(model);

        if (!result)
        {
            TempData["Error"] =
                "Update failed.";

            return View(model);
        }

        TempData["Success"] =
            "Updated successfully.";

        return Json(new { success = true, message = $"MenuVariation {model.Name} Updated Successfully of Id:{model.MenuVariationId}" });

    }


    [Permission(Permissions.MenuVariation.Delete)]
    [HttpPost]
    public async Task<IActionResult> Delete(int MenuVariationId)
    {
        try
        {
            if (MenuVariationId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid MenuVariation. Please Contact Support."
                });
            }

            //Check If MenuVariation Exists in Menu
            var menuVariationExistsCheck = await _menu.CheckMenuVariationExistsByMenuVariationId(MenuVariationId, SessionHelper.GetBranchId(_httpContextAccessor));
            if (menuVariationExistsCheck)
            {
                return Json(new { success = false, message = "Cannot Delete Menuvariation. MenuVariation Transactions Exists" });

            }

            var result = await _service.DeleteAsync(MenuVariationId);

            if (!result)
            {
                return Json(new
                {
                    success = false,
                    message = "Delete failed"
                });
            }

            return Json(new
            {
                success = true,
                message = "Deleted successfully"
            });
        }
        catch (Exception)
        {

            throw;
        }
    }

    [HttpGet("getMenuVariationById")]
    public async Task<IActionResult> getMenuVariationById(int MenuId, int MenuHeaderId)
    {
        try
        {
            CommonListDto commonListDto = new();
            var menuHeader = await _menuHeader.GetByIdAsync(MenuHeaderId);
            var menu = await _menu.GetByIdAsync(MenuId);
            var MenuVariation = await _service.GetByMenuIdAsync(MenuId);

            commonListDto.menuHeaderDto = menuHeader;
            commonListDto.menuDto = menu;
            commonListDto.menuVariationDtos = MenuVariation;

            return Json(new { success = true, message = "MenuVariation rerieved Successfully", data = commonListDto });
        }
        catch (Exception)
        {

            throw;
        }
    }


    public async Task<IActionResult> getMenuVariationsByMenuId(int id)
    {
        try
        {
            var MenuVariation = await _service.GetByIdAsync(id);
            return Json(new { success = true, message = "MenuVariation rerieved Successfully", data = MenuVariation });
        }
        catch (Exception)
        {

            throw;
        }
    }


}