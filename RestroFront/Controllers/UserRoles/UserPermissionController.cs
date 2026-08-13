using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestaurantManagementSystem.Web.Common;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class UserPermissionController : Controller
{
    private readonly IUserPermissionService _service;
    private readonly IStaffService _staffService;
    private readonly IRolePermissionService _rolePermissionService;
    public UserPermissionController(
        IUserPermissionService service, IStaffService staffService, IRolePermissionService rolePermissionService)
    {
        _service = service;
        _staffService = staffService;
        _rolePermissionService = rolePermissionService;
    }

  
    [Permission(Permissions.UserPermission.View)]

    public async Task<IActionResult> Index()
    {
        var users = await _staffService.GetAllAsync();
        ViewBag.Users = users.Items;        // dropdown source
        ViewBag.Permissions = await _rolePermissionService.GetAllPermissionsAsync(); // checkbox grid source
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetAssigned(string userId, string roleId)
    {
        var userRoleId = await _rolePermissionService.GetRoleIdByUserIdAsync(userId);
        var result = await _service.GetAssignedAsync(userId, userRoleId);
        return Json(result); // { roleDefaultIds: [...], overrides: [...] }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign([FromBody] AssignUserPermissionDto dto)
    {
        var success = await _service.AssignAsync(dto);
        return Json(new { success });
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        UserPermissionDto model)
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

        return Json(new { success = true, message = $"UserPermission {model.UserPermissionId} Created Successfully" });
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
            var UserPermission =
                JsonConvert.DeserializeObject<UserPermissionDto>(model);

            if (UserPermission == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid data."
                });
            }

            UserPermission.ModifiedBy =  User.Identity?.Name;

            UserPermission.ModifiedDate =  DateTime.Now;

            var result =
                await _service.UpdateAsync(UserPermission);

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
    public async Task<IActionResult> Delete(int UserPermissionId)
    {
        try
        {
            if (UserPermissionId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid UserPermission. Please Contact Support."
                });
            }
            var result = await _service.DeleteAsync(UserPermissionId);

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


    public async Task<IActionResult> getUserPermissionById(int id)
    {
        try
        {
            var UserPermission = await _service.GetByIdAsync(id);
            return Json(new { success = true, message = "UserPermission rerieved Successfully", data = UserPermission });
        }
        catch (Exception)
        {

            throw;
        }
    }
}