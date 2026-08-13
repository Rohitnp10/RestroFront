using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Setup;
using RestaurantManagementSystem.Application.DTOs.Dashboard;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Helpers;
using RestroFront.Helpers;
using RestroFront.Models;
using System.Diagnostics;
using System.Security.Claims;



namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class SettingController : Controller
{
    private readonly ISettingService _service;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public SettingController(
        ISettingService service, IHttpContextAccessor httpContextAccessor)
    {
        _service = service;
        _httpContextAccessor = httpContextAccessor;
    }

    [Permission(Permissions.Setting.View)]
    public async Task<IActionResult> Index(
        int page = 1,
        string? search = null)
    {
        var settingIsVat = await _service.GetByValueAsync("IsVat");
        var settingIsMenuVatInclusive = await _service.GetByValueAsync("IsMenuVatInclusive");

        List<SettingDto> settingDto = new();
        var result =
            await _service.GetAllAsync(
                page,
                10,
                search);
        settingDto = result.Items;

      

        var systemSetting = new
        {
            IsVat = settingIsVat?.Value ?? "",
            IsMenuVatInclusive = settingIsMenuVatInclusive?.Value ?? ""
        };

    

        ViewBag.SystemSetting = System.Text.Json.JsonSerializer.Serialize(systemSetting);

        return View(settingDto);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        SettingDto model)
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

        return Json(new { success = true, message = $"Setting {model.Value} Created Successfully" });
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
            var Setting =
                JsonConvert.DeserializeObject<SettingDto>(model);

            if (Setting == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid data."
                });
            }

            Setting.ModifiedBy =  User.Identity?.Name;

            Setting.ModifiedDate =  DateTime.Now;

            var result =
                await _service.UpdateAsync(Setting);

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


    [HttpGet]
    [ValidateAntiForgeryToken]
    [Route("Setting/UpdateSetting")]
    public async Task<IActionResult> UpdateSetting(int settingId, string value)
    {
        try
        {
            if (settingId <= 0)
            {
                return Json(new { success = false, message = "Invalid data." });
            }

            var setting = await _service.GetByIdAsync(settingId);

            if (setting == null)
            {
                return Json(new { success = false, message = "Setting not found." });
            }

            if (setting.Key == "IsMenuVatInclusive")
            {
                var vatSetting = await _service.GetByValueAsync("IsVat");
                if(vatSetting is not null && vatSetting.Value == "false")
                {
                    return Json(new { success = false, message ="Turn on The Vat setting First"});
                }
               
            }

            if(setting.Key == "IsVat")
            {
                if(value == "false")
                {
                    var IsMenuInclusiveSetting = await _service.GetByValueAsync("IsMenuVatInclusive");
                    if(IsMenuInclusiveSetting is not null && IsMenuInclusiveSetting.Value == "true")
                    {
                        return Json(new { success = false, message = "Turn Of The Vat IsMenuVatInclusive Setting First" });
                    }

                }
            }

            setting.Value = value;
            setting.ModifiedBy = User.Identity?.Name;
            setting.ModifiedDate = DateTime.Now;

            var result = await _service.UpdateAsync(setting);

            if (!result)
            {
                return Json(new { success = false, message = "Update failed." });
            }

            return Json(new { success = true, message = "Setting updated successfully." });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int SettingId)
    {
        try
        {
            if (SettingId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid Setting. Please Contact Support."
                });
            }
            var result = await _service.DeleteAsync(SettingId);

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


    public async Task<IActionResult> getSettingById(int id)
    {
        try
        {
            var Setting = await _service.GetByIdAsync(id);
            return Json(new { success = true, message = "Setting rerieved Successfully", data = Setting });
        }
        catch (Exception)
        {

            throw;
        }
    }
}