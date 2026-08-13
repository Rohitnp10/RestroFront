using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Web.Common;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class PaymentOptionsController : Controller
{
    private readonly IPaymentOptionsService _service;
    private readonly MVCDropdownHelper _helper;
    private readonly ISettingService _settingService;

    public PaymentOptionsController(
        IPaymentOptionsService service, MVCDropdownHelper helper, ISettingService settingService)
    {
        _service = service;
        _helper = helper;
        _settingService = settingService;
    }

    [Permission(Permissions.PaymentOptions.View)]

    public async Task<IActionResult> Index(
        int page = 1,
        string? search = null)
    {
        PaymentOptionsOperationsDto paymentOptionsOperations = new();
        var result =
            await _service.GetAllAsync(
                page,
                10,
                search);
        paymentOptionsOperations.PaymentOptionsDtos = result.Items;

        return View(paymentOptionsOperations);
    }


    [Permission(Permissions.PaymentOptions.Create)]
    public async Task<IActionResult> Create()
    {
        try
        {
            ViewBag.Outlets = await _helper.GetOutletDropdownAsync(null, true);
            return View();
        }
        catch (Exception)
        {

            throw;
        }
    }

    [Permission(Permissions.PaymentOptions.Create)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PaymentOptionsDto model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check If Name value Already Exists
            var duplicateCheck = await _settingService.CheckDuplicateAsync(
                tableName: "PaymentOptions",
                columnName1: "PaymentOptionsId",
                value1: model.Name);

            if (duplicateCheck)
            {
                return Json(new { success = false, message = $"PaymentOptions {model.Name} Already Exists" });
            }

            var result =
                await _service.CreateAsync(model);

            if (!result)
            {
                TempData["Error"] =
                    "Failed to create PaymentOptions header.";

                return Json(new { success = false, message = $"Failed to Create PaymentOptions" });
            }

            TempData["Success"] =
                "PaymentOptions Header created successfully.";

            return Json(new { success = true, message = $"PaymentOptions {model.Name} Header created successfully." });
        }
        catch (Exception)
        {

            throw;
        }
    }


    [Permission(Permissions.PaymentOptions.Edit)]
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


    [Permission(Permissions.PaymentOptions.Edit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(PaymentOptionsDto model)
    {
        if (!ModelState.IsValid)
        {
            return Json(new { success = false, message = $"Failed to Update PaymentOptions" });

        }

        // Check If Name value Already Exists
        var duplicateCheck = await _settingService.CheckDuplicateAsync(
            tableName: "PaymentOptions",
            columnName1: "PaymentOptionsId",
            value1: model.Name,
            idColumnName: "PaymentOptionsId",
            excludeId: model.PaymentOptionsId);

        if (duplicateCheck)
        {
            return Json(new { success = false, message = $"PaymentOptions {model.Name} Already Exists" });
        }

        var result =
            await _service.UpdateAsync(model);

        if (!result)
        {
            TempData["Error"] = "Update failed.";
            return Json(new { success = false, message = $"Failed to Update PaymentOptions" });
        }

        TempData["Success"] = "Updated successfully.";
        return Json(new { success = true, message = $"PaymentOptions {model.Name} updated successfully for PaymentOptions Id {model.PaymentOptionsId}." });
    }



    [Permission(Permissions.PaymentOptions.Delete)]
    [HttpPost]
    public async Task<IActionResult> Delete(int PaymentOptionsId)
    {
        try
        {
            var result = await _service.DeleteAsync(PaymentOptionsId);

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

    [Route("GetPaymentOptionsById")]
    public async Task<IActionResult> getPaymentOptionsById(int PaymentOptionsId)
    {
        try
        {
            var PaymentOptions = await _service.GetByIdAsync(PaymentOptionsId);
            return Json(new { success = true, message = "PaymentOptions rerieved Successfully", data = PaymentOptions });
        }
        catch (Exception)
        {

            throw;
        }
    }


    [Route("PaymentOptions")]
    public async Task<IActionResult> PaymentOptions()
    {
        try
        {
            var paymentOptions = await _service.GetAllAsync();
            return Json(new { success= true, data = paymentOptions });
        }
        catch (Exception)
        {

            throw;
        }
    }







}