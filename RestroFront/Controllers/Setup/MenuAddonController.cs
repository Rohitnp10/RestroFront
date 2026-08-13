using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Helpers;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]
public class MenuAddonController : Controller
{
    private readonly IMenuAddonService _service;
    private readonly MVCDropdownHelper _helper;
    private readonly IMenuService _menuService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ISettingService _settingService;

    public MenuAddonController(
        IMenuAddonService service, MVCDropdownHelper helper, IMenuService menuService, IHttpContextAccessor httpContextAccessor, ISettingService settingService)
    {
        _service = service;
        _helper = helper;
        _menuService = menuService;
        _httpContextAccessor = httpContextAccessor;
        _settingService = settingService;
    }

    [Permission(Permissions.MenuAddons.View)]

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


    [Permission(Permissions.MenuAddons.Create)]

    public async Task<IActionResult> Create()
    {
        try
        {
            ViewBag.Outlets = await _helper.GetOutletDropdownAsync(null,true);
            return View();
        }
        catch (Exception)
        {

            throw;
        }
    }

    [Permission(Permissions.MenuAddons.Create)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MenuAddonDto model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            // Check If Name value Already Exists
            var duplicateCheck = await _settingService.CheckDuplicateAsync(
                tableName: "MenuAddon",
                columnName1: "MenuAddonId",
                value1: model.Name);

            if (duplicateCheck)
            {
                return Json(new { success = false, message = $"MenuAddon {model.Name} Already Exists" });
            }


            var result =
                await _service.CreateAsync(model);

            if (!result)
            {
                TempData["Error"] =
                    "Failed to create MenuAddon header.";

                return Json(new { success = false, message = $"Failed to Create MenuAddon" });
            }

            TempData["Success"] =
                "MenuAddon Header created successfully.";

            return Json(new { success = true, message = $"MenuAddon {model.Name} Header created successfully." });
        }
        catch (Exception)
        {

            throw;
        }
    }


    [Permission(Permissions.MenuAddons.Edit)]

    public async Task<IActionResult> Edit(int id)
    {
        try
        {

            ViewBag.Outlets = await _helper.GetOutletDropdownAsync(null, true);
            var data = await _service.GetByIdAsync(id);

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

    [Permission(Permissions.MenuAddons.Edit)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromBody]MenuAddonDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Check If Name value Already Exists
        var duplicateCheck = await _settingService.CheckDuplicateAsync(
            tableName: "MenuAddon",
            columnName1: "MenuAddonId",
            value1: model.Name,
            idColumnName: "MenuAddonId",
            excludeId: model.MenuAddonId);

        if (duplicateCheck)
        {
            return Json(new { success = false, message = $"MenuAddon {model.Name} Already Exists" });
        }


        var result =
            await _service.UpdateAsync(model);

        if (!result)
        {
            TempData["Error"] = "Update failed.";
            return Json(new { success = false, message = $"Failed to Update MenuAddon" });
        }

        TempData["Success"] = "Updated successfully.";
        return Json(new { success = true, message = $"MenuAddon {model.Name} updated successfully for MenuAddon Id {model.MenuAddonId}." });
    }

    [Permission(Permissions.MenuAddons.Delete)]

    [HttpPost]
    public async Task<IActionResult> Delete(int MenuAddonId)
    {
        try
        {

            if (MenuAddonId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid MenuAddon. Please Contact Support."
                });
            }

            //Check If MenuVariation Exists in Menu
            var menuAddonExistsCheck = await _menuService.CheckMenuAddonExistsByMenuAddonId(MenuAddonId, SessionHelper.GetBranchId(_httpContextAccessor));
            if (menuAddonExistsCheck)
            {
                return Json(new { success = false, message = "Cannot Delete MenuAddon. MenuAddon Transactions Exists" });

            }


            var result = await _service.DeleteAsync(MenuAddonId);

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

    [Route("GetAllAddons")]
    public async Task<IActionResult> GetAllAddons()
    {
        try
        {
            var addons = await _service.GetAllAsync();
            return Json(new { success = true, data = addons });
        }
        catch (Exception)
        {

            throw;
        }
    }


    [Route("GetAddonById")]
    public async Task<IActionResult> GetAddonById(int AddonId)
    {
        try
        {
            var addon = await _service.GetByIdAsync(AddonId);
            return Json(new { success = true, data = addon });
        }
        catch (Exception)
        {

            throw;
        }
    }



}