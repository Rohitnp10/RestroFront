using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Helpers;
using RestaurantManagementSystem.Web.Services.Implementations;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class EpayController : Controller
{
    private readonly IEpayService _service;
    private readonly IBillService _billService;
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly ISettingService _settingService;


    public EpayController(
        IEpayService service, IBillService billService, IHttpContextAccessor contextAccessor, ISettingService settingService)
    {
        _service = service;
        _billService = billService;
        _contextAccessor = contextAccessor;
        _settingService = settingService;
    }

    [Permission(Permissions.Epay.View)]
    public async Task<IActionResult> Index(
        int page = 1,
        string? search = null)
    {
        EpayOperationsDto epayOperations = new();
        var result =
            await _service.GetAllAsync(
                page,
                10,
                search);
        epayOperations.EpayDtos = result.Items;
        return View(epayOperations);
    }

    [Permission(Permissions.Epay.Create)]
    public IActionResult Create()
    {
        return View();
    }

    [Permission(Permissions.Epay.Create)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        EpayDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Check If Name value Already Exists
        var duplicateCheck = await _settingService.CheckDuplicateAsync(
            tableName: "Epay",
            columnName1: "Name",
            value1: model.Name);

        if (duplicateCheck)
        {
            return Json(new { success = false, message = $"Epay {model.Name} Already Exists" });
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

        return Json(new { success = true, message = $"Epay {model.Name} Created Successfully" });
    }



    [Permission(Permissions.Epay.Edit)]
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


    [Permission(Permissions.Epay.Edit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EpayDto model)
    {
        if (!ModelState.IsValid)
        {
            return Json(new { success = false, message = $"Failed to Update Epay" });

        }

        // Check If Name value Already Exists
        var duplicateCheck = await _settingService.CheckDuplicateAsync(
            tableName: "Epay",
            columnName1: "Name",
            value1: model.Name,
            idColumnName:"EpayId",
            excludeId: model.EpayId);

        if (duplicateCheck)
        {
            return Json(new { success = false, message = $"Menu {model.Name} Already Exists" });
        }

        var result =
            await _service.UpdateAsync(model);

        if (!result)
        {
            TempData["Error"] = "Update failed.";
            return Json(new { success = false, message = $"Failed to Update Epay" });
        }

        TempData["Success"] = "Updated successfully.";
        return Json(new { success = true, message = $"Epay {model.Name} updated successfully for Epay Id {model.EpayId}." });
    }

    [Permission(Permissions.Epay.Delete)]
    [HttpPost]
    public async Task<IActionResult> Delete(int EpayId)
    {
        try
        {
            if (EpayId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid Epay. Please Contact Support."
                });
            }
            //Check Epay is used in any bill
            var EpayInBill = await _billService.CheckIfBillPaymentDetailExistsByEpayId(EpayId, SessionHelper.GetBranchId(_contextAccessor));

            if(EpayInBill)
            {
                return Json(new
                {
                    success = false,
                    message = "Epay is used in bill Payment. Cannot delete."
                }); 
            }
            var result = await _service.DeleteAsync(EpayId);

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

    [Route("GetEpayById")]
    public async Task<IActionResult> GetEpayById(int EpayId)
    {
        try
        {
            var Epay = await _service.GetByIdAsync(EpayId);
            return Json(new { success = true, message = "Epay rerieved Successfully", data = Epay });
        }
        catch (Exception)
        {

            throw;
        }
    }

    [Route("GetAllEpays")]
    public async Task<IActionResult> GetAllEpays()
    {
        try
        {
            var Epay = await _service.GetAllAsync();
            return Json(new { success = true, message = "Epay rerieved Successfully", data = Epay });
        }
        catch (Exception)
        {

            throw;
        }
    }


}