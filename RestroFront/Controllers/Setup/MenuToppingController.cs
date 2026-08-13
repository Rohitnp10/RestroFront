using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Helpers;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Setup;
using static RestaurantManagementSystem.Web.Common.Permissions;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class MenuToppingController : Controller
{
    private readonly IMenuToppingService _service;
    private readonly MVCDropdownHelper _helper;
    private readonly IMenuService _menuService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ISettingService _settingService;

    public MenuToppingController(
        IMenuToppingService service, MVCDropdownHelper helper, IMenuService menuService, IHttpContextAccessor httpContextAccessor, ISettingService settingService)
    {
        _service = service;
        _helper = helper;
        _menuService = menuService;
        _httpContextAccessor = httpContextAccessor;
        _settingService = settingService;
    }

    [Permission(Permissions.MenuTopping.View)]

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


    [Permission(Permissions.MenuTopping.Create)]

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

    [Permission(Permissions.MenuTopping.Create)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MenuToppingDto model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            // Check If Name value Already Exists
            var duplicateCheck = await _settingService.CheckDuplicateAsync(
                tableName: "MenuTopping",
                columnName1: "MenuToppingId",
                value1: model.Name);

            if (duplicateCheck)
            {
                return Json(new { success = false, message = $"MenuTopping {model.Name} Already Exists" });
            }

            var result =
                await _service.CreateAsync(model);

            if (!result)
            {
                TempData["Error"] =
                    "Failed to create MenuTopping header.";

                return Json(new { success = false, message = $"Failed to Create MenuTopping" });
            }

            TempData["Success"] =
                "MenuTopping Header created successfully.";

            return Json(new { success = true, message = $"MenuTopping {model.Name} Header created successfully." });
        }
        catch (Exception)
        {

            throw;
        }
    }


    [Permission(Permissions.MenuTopping.Edit)]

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


    [Permission(Permissions.MenuTopping.Edit)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromBody]MenuToppingDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Check If Name value Already Exists
        var duplicateCheck = await _settingService.CheckDuplicateAsync(
            tableName: "MenuTopping",
            columnName1: "MenuToppingId",
            value1: model.Name,
            idColumnName: "MenuToppingId",
            excludeId: model.MenuToppingId);

        if (duplicateCheck)
        {
            return Json(new { success = false, message = $"MenuTopping {model.Name} Already Exists" });
        }

        var result =
            await _service.UpdateAsync(model);

        if (!result)
        {
            TempData["Error"] = "Update failed.";
            return Json(new { success = false, message = $"Failed to Update MenuTopping" });
        }

        TempData["Success"] = "Updated successfully.";
        return Json(new { success = true, message = $"MenuTopping {model.Name} updated successfully for MenuTopping Id {model.MenuToppingId}." });
    }


    [Permission(Permissions.MenuTopping.Delete)]

    [HttpPost]
    public async Task<IActionResult> Delete(int MenuToppingId)
    {
        try
        {
            if (MenuToppingId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid MenuTopping. Please Contact Support."
                });
            }

            //Check If MenuVariation Exists in Menu
            var menuMenuToppingExistsCheck = await _menuService.CheckMenuToppingExistsByMenuToppingId(MenuToppingId, SessionHelper.GetBranchId(_httpContextAccessor));
            if (menuMenuToppingExistsCheck)
            {
                return Json(new { success = false, message = "Cannot Delete MenuTopping. MenuTopping Transactions Exists" });

            }


            var result = await _service.DeleteAsync(MenuToppingId);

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

    [Route("GetAllToppings")]
    public async Task<IActionResult> GetAllToppings()
    {
        try
        {
            var toppings = await _service.GetAllAsync();
            return Json(new { success = true, data = toppings });
        }
        catch (Exception)
        {

            throw;
        }
    }


    [Route("GetToppingById")]
    public async Task<IActionResult> GetToppingById(int ToppingId)
    {
        try
        {
            var topping = await _service.GetByIdAsync(ToppingId);
            return Json(new { success = true, data = topping });
        }
        catch (Exception)
        {

            throw;
        }
    }





}