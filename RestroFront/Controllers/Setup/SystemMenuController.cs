using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]
public class SystemMenuController : Controller
{
    private readonly ISystemMenuService _service;

    public SystemMenuController(
        ISystemMenuService service)
    {
        _service = service;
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
        SystemMenuDto model)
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
                "Failed to create SystemMenu.";

            return Json(new { success = false, message = $"Error Occured while Creating SystemMenu." });
        }

        TempData["Success"] =
            "SystemMenu created successfully.";
        return Json(new{ success =  true, message = $"SystemMenu {model.Key} created successfully." });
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
        SystemMenuDto model)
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

            return Json(new { success = false, message = $"Error Occured while Updating SystemMenu {model.Key}." });
        }

        TempData["Success"] =
            "Updated successfully.";

        return Json(new { success = true, message = $"SystemMenu {model.Key} updated successfully for SystemMenuId={model.SystemMenuId}." });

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
}