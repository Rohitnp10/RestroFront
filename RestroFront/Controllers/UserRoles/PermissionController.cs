using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class PermissionController : Controller
{
    private readonly IPermissionService _service;

    public PermissionController(
        IPermissionService service)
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
        PermissionDto model)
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
                "Failed to create menu header.";

            return View(model);
        }

        TempData["Success"] =
            "Menu Header created successfully.";

        return Json(new { success = true, message = $"Permission {model.PermissionId} Created Successfully" });
    }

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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string model)
    {
        try
        {
            var Permission =
                JsonConvert.DeserializeObject<PermissionDto>(model);

            if (Permission == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid data."
                });
            }

            Permission.ModifiedBy =  User.Identity?.Name;

            Permission.ModifiedDate =  DateTime.Now;

            var result =
                await _service.UpdateAsync(Permission);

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

    [HttpPost]
    public async Task<IActionResult> Delete(int PermissionId)
    {
        try
        {
            if (PermissionId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid Permission. Please Contact Support."
                });
            }
            var result = await _service.DeleteAsync(PermissionId);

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


    public async Task<IActionResult> getPermissionById(int id)
    {
        try
        {
            var Permission = await _service.GetByIdAsync(id);
            return Json(new { success = true, message = "Permission rerieved Successfully", data = Permission });
        }
        catch (Exception)
        {

            throw;
        }
    }
}