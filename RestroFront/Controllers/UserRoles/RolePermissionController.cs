using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestaurantManagementSystem.Domain.Entities.UserRoles.RolePermission;
using RestaurantManagementSystem.Web.Common;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Security;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class RolePermissionController : Controller
{
    private readonly IRolePermissionService _service;
    private readonly MVCDropdownHelper mvcDropdownHelper;
    public RolePermissionController(
        IRolePermissionService service, MVCDropdownHelper mvcDropdownHelper)
    {
        _service = service;
        this.mvcDropdownHelper = mvcDropdownHelper;
    }



    [Permission(Permissions.RolePermission.View)]

    public async Task<IActionResult> Index()
    {
        ViewBag.Roles = await mvcDropdownHelper.GetRoleDropdownAsync();          // e.g. from AspNetRoles
        ViewBag.Permissions = await _service.GetAllPermissionsAsync(); // hits GetAllPermissions above
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetAssigned(int roleId)
    {
        var assignedIds = await _service.GetByRoleAsync(roleId); // hits GetByRole/{roleId}
        return Json(assignedIds);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign([FromBody] AssignRolePermissionDto dto)
    {
        var success = await _service.AssignAsync(dto); // hits POST Assign
        return Json(new { success });
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        RolePermissionDto model)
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

        return Json(new { success = true, message = $"RolePermission {model.RolePermissionId} Created Successfully" });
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
            var RolePermission =
                JsonConvert.DeserializeObject<RolePermissionDto>(model);

            if (RolePermission == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid data."
                });
            }

            RolePermission.ModifiedBy =  User.Identity?.Name;

            RolePermission.ModifiedDate =  DateTime.Now;

            var result =
                await _service.UpdateAsync(RolePermission);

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
    public async Task<IActionResult> Delete(int RolePermissionId)
    {
        try
        {
            if (RolePermissionId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid RolePermission. Please Contact Support."
                });
            }
            var result = await _service.DeleteAsync(RolePermissionId);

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


    public async Task<IActionResult> getRolePermissionById(int id)
    {
        try
        {
            var RolePermission = await _service.GetByIdAsync(id);
            return Json(new { success = true, message = "RolePermission rerieved Successfully", data = RolePermission });
        }
        catch (Exception)
        {

            throw;
        }
    }
}