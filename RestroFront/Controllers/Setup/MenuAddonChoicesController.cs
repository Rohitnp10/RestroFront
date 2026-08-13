using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]
public class MenuAddonChoicesController : Controller
{
    private readonly IMenuAddonChoicesService _service;
    private readonly MVCDropdownHelper _helper;

    public MenuAddonChoicesController(
        IMenuAddonChoicesService service, MVCDropdownHelper helper)
    {
        _service = service;
        _helper = helper;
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MenuAddonChoicesDto model)
    {
        try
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
                    "Failed to create MenuAddonChoices header.";

                return Json(new { success = false, message = $"Failed to Create MenuAddonChoices" });
            }

            TempData["Success"] =
                "MenuAddonChoices Header created successfully.";

            return Json(new { success = true, message = $"MenuAddonChoices {model.Name} Header created successfully." });
        }
        catch (Exception)
        {

            throw;
        }
    }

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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(MenuAddonChoicesDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result =
            await _service.UpdateAsync(model);

        if (!result)
        {
            TempData["Error"] = "Update failed.";
            return Json(new { success = false, message = $"Failed to Update MenuAddonChoices" });
        }

        TempData["Success"] = "Updated successfully.";
        return Json(new { success = true, message = $"MenuAddonChoices {model.Name} updated successfully for MenuAddonChoices Id {model.MenuAddonChoicesId}." });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int MenuAddonChoicesId)
    {
        try
        {
            var result = await _service.DeleteAsync(MenuAddonChoicesId);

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
}