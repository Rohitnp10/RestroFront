using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Web.Common;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

public class StaffController : Controller
{
    private readonly IStaffService _service;
    private readonly MVCDropdownHelper _helper;
    private readonly ISettingService _settingService;
    public StaffController(
        IStaffService service, MVCDropdownHelper helper, ISettingService settingService)
    {
        _service = service;
        _helper = helper;
        _settingService = settingService;
    }

    [Permission(Permissions.Staff.View)]
    public async Task<IActionResult> Index(
    int page = 1,
    string? search = null)
    {
        StaffOperationsDto staffOperationsDto = new()
        {
            StaffDto = new StaffDto()
        };

        var result = await _service.GetAllAsync(
            page,
            10,
            search);

        staffOperationsDto.StaffDtos = result.Items;

        return View(staffOperationsDto);
    }

    [Permission(Permissions.Staff.Create)]
    public async Task<IActionResult> Create()
    {
        ViewBag.Roles = await _helper.GetRoleDropdownAsync(includeBlank: true);
        return View();
    }


    [Permission(Permissions.Staff.Create)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        StaffDto model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = $"Please Fill all the fields" });
            }

            // Check If Name value Already Exists
            var duplicateCheck = await _settingService.CheckDuplicateAsync(
                tableName: "Staff",
                columnName1: "ContactNumber",
                value1: model.ContactNumber);

            if (duplicateCheck)
            {
                return Json(new { success = false, message = $"Staff with Contact {model.ContactNumber} Already Exists" });
            }


            model.RoleName = model.Designation;
            var result =
                await _service.CreateAsync(model);

            if (!result)
            {
                TempData["Error"] =
                    "Failed to create staff.";

                return View(model);
            }

            TempData["Success"] =
                "Staff created successfully.";

            return Json(new { success = true, message = $"Staff {model.FirstName} Created Successfully" });
        }
        catch (Exception ex)
        {

            return Json(new { success = false, message = ex.Message });
        }
    }


    [Permission(Permissions.Staff.Edit)]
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


    [Permission(Permissions.Staff.Edit)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        StaffDto model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
      .Where(x => x.Value?.Errors.Count > 0)
      .SelectMany(x => x.Value!.Errors)
      .Select(x => x.ErrorMessage)
      .Where(x => !string.IsNullOrWhiteSpace(x))
      .ToList();

                return Json(new
                {
                    success = false,
                    message = string.Join("<br>", errors)
                });
            }

            // Check If Name value Already Exists
            var duplicateCheck = await _settingService.CheckDuplicateAsync(
                tableName: "Staff",
                columnName1: "ContactNumber",
                value1: model.ContactNumber,
                idColumnName: "StaffId",
                excludeId: model.StaffId);

            if (duplicateCheck)
            {
                return Json(new { success = false, message = $"Staff {model.ContactNumber} Already Exists" });
            }


            model.RoleName = model.Designation;
            var result = await _service.UpdateAsync(model);

            if (!result)
            {
                TempData["Error"] =
                    "Update failed.";

                return View(model);
            }

            TempData["Success"] =
                "Updated successfully.";

            return Json(new { success = true, message = $"Staff {model.FirstName} Updated Successfully of Id:{model.StaffId}" });
        }
        catch (Exception ex)
        {

            return Json(new { success = false, message = ex.Message });
        }

    }



    [Permission(Permissions.Staff.Delete)]

    [HttpPost]
    public async Task<IActionResult> Delete(int StaffId)
    {
        try
        {
            if (StaffId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid Staff. Please Contact Support."
                });
            }
            var result = await _service.DeleteAsync(StaffId);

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

    [Route("getStaffById")]
    public async Task<IActionResult> getStaffById(int StaffId)
    {
        try
        {
            var Staff = await _service.GetByIdAsync(StaffId);
            return Json(new { success = true, message = "Staff rerieved Successfully", data = Staff });
        }
        catch (Exception)
        {

            throw;
        }
    }

    [Route("getRoles")]
    public async Task<IActionResult> getRoles()
    {
        try
        {
            var roles = await _helper.GetRoleDropdownAsync(includeBlank: true);
            return Json(new { success = true, data = roles });
        }
        catch (Exception)
        {

            throw;
        }
    }

}