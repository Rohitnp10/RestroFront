using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Helpers;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;
using static RestaurantManagementSystem.Web.Common.Permissions;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class MenuHeaderController : Controller
{
    private readonly IMenuHeaderService _service;
    private readonly ISettingService _settingService;
    private readonly IMenuService _menuService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public MenuHeaderController(
        IMenuHeaderService service, ISettingService settingService, IMenuService menuService, IHttpContextAccessor httpContextAccessor)
    {
        _service = service;
        _settingService = settingService;
        _menuService = menuService;
        _httpContextAccessor = httpContextAccessor;
    }

    [Permission(Permissions.MenuHeader.View)]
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

    [Permission(Permissions.MenuHeader.Create)]

    public IActionResult Create()
    {
        return View();
    }


    [Permission(Permissions.MenuHeader.Create)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        MenuHeaderDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        // Check If Name value Already Exists

        var duplicateCheck = await _settingService.CheckDuplicateAsync(
         tableName: "MenuHeader",
         columnName1: "Title",
         value1: model.Title);

        if (duplicateCheck)
        {
            return Json(new { success = false, message = $"MenuHeader {model.Title} Already Exists" });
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

        return Json(new { success = true, message = $"MenuHeader {model.Title} Created Successfully" });
    }

    [Permission(Permissions.MenuHeader.Edit)]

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

    [Permission(Permissions.MenuHeader.Edit)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string model)
    {
        try
        {
            var menuHeader =
                JsonConvert.DeserializeObject<MenuHeaderDto>(model);

            //Duplicate Value Check
            var duplicateCheck = await _settingService.CheckDuplicateAsync(
            tableName: "MenuHeader",
            columnName1: "Title",
            value1: menuHeader.Title,
            idColumnName: "MenuHeaderId",
            excludeId: menuHeader.MenuHeaderId);

            if (duplicateCheck)
            {
                return Json(new { success = false, message = $"MenuHeader {menuHeader.Title} Already Exists" });
            }

            if (menuHeader == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid data."
                });
            }

            menuHeader.ModifiedBy =  User.Identity?.Name;

            menuHeader.ModifiedDate =  DateTime.Now;

            var result =
                await _service.UpdateAsync(menuHeader);

            if (!result)
            {
                return Json(new
                {
                    success = false,
                    message = "Update failed."
                });
            }

            return Json(new
            {
                success = true,
                message = "Menu Header updated successfully."
            });
        }
        catch (Exception ex)
        {
            return Json(new
            {
                success = false,
                message = ex.Message
            });
        }
    }


    [Permission(Permissions.MenuHeader.Delete)]

    [HttpPost]
    public async Task<IActionResult> Delete(int MenuHeaderId)
    {
        try
        {
            if (MenuHeaderId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid MenuHeader. Please Contact Support."
                });
            }

            //Check If MenuHeader Exists in Menu
            var menuHeaderExistsCheck = await _menuService.CheckMenuHeaderExistsByMenuHeaderId(MenuHeaderId,SessionHelper.GetBranchId(_httpContextAccessor));
            if (menuHeaderExistsCheck)
            {
                return Json(new { success = false, message = "Cannot Delete MenuHeader. Menu Exists Under this MenuHeader" });

            }

            var result = await _service.DeleteAsync(MenuHeaderId);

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



    public async Task<IActionResult> getMenuHeaderById(int id)
    {
        try
        {
            var menuHeader = await _service.GetByIdAsync(id);
            return Json(new { success = true, message = "MenuHeader rerieved Successfully", data = menuHeader });
        }
        catch (Exception)
        {

            throw;
        }
    }
}