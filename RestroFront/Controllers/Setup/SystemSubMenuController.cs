using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class SystemSubMenuController : Controller
{
    private readonly ISystemSubMenuService _service;
    private readonly ISystemMenuService _menuService;

    public SystemSubMenuController(
        ISystemSubMenuService service,
        ISystemMenuService menuService)
    {
        _service = service;
        _menuService = menuService;
    }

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

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        SystemSubMenuDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result =
            await _service.CreateAsync(model);

        if (!result)
        {
            TempData["Error"] =
                "Failed to create SystemSubMenu.";

            return Json(new { success = false, message = $"Error Occured while Creating SystemSubMenu." });
        }

        TempData["Success"] =
            "SystemSubMenu created successfully.";
        return Json(new{ success =  true, message = $"SystemSubMenu {model.RouteUrl} created successfully." });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var data =
            await _service.GetByIdAsync(id);

        if (data == null)
        {
            return NotFound();
        }

       

        return View(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        SystemSubMenuDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result =
            await _service.UpdateAsync(model);

        if (!result)
        {
            TempData["Error"] =
                "Update failed.";

            return Json(new { success = false, message = $"Error Occured while Updating SystemSubMenu {model.RouteUrl}." });
        }

        TempData["Success"] =
            "Updated successfully.";

        return Json(new { success = true, message = $"SystemSubMenu {model.RouteUrl} updated successfully for SystemSubMenuId={model.SystemSubMenuId}." });

    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var result =
            await _service.DeleteAsync(id);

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

    [HttpGet]
    public async Task<IActionResult> SubMenusList(int SystemMenuId)
    {
        try
        {
            var subMenus = await _service.GetSubSytemListBySystemMenuId(SystemMenuId);

            // Heading for the tile page — falls back gracefully if the
            // parent menu can't be resolved.
            var systemMenu = await _menuService.GetByIdAsync(SystemMenuId);

            ViewBag.MenuName = systemMenu?.Value;
            ViewBag.MenuDescription = systemMenu?.Description;

            return View("SystemSubMenuCard", subMenus);
        }
        catch (Exception)
        {

            throw;
        }
    }


}