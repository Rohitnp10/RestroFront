using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestaurantManagementSystem.Web.Common;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class BankInOutController : Controller
{
    private readonly IBankInOutService _service;
    private readonly MVCDropdownHelper _mvcDropdown;

    public BankInOutController(
        IBankInOutService service, MVCDropdownHelper mvcDropdown)
    {
        _service = service;
        _mvcDropdown = mvcDropdown;
    }

    [Permission(Permissions.BankInOut.View)]

    public async Task<IActionResult> Index(
        int page = 1,
        string? search = null)
    {
        BankInOutDto bankInOutDto = new();
        BankInOutOperationsDto bankInOutOperationsDto = new();
        var result =
            await _service.GetAllAsync(
                page,
                10,
                search);
        bankInOutOperationsDto.BankInOutDtos = result.Items;
        bankInOutOperationsDto.BankInOutDto = bankInOutDto;
        ViewBag.BankLists = await _mvcDropdown.GetBankDropdownAsync(null, true);
        ViewBag.DebtorLists = await _mvcDropdown.GetDebtorDropdownAsync(null, true);
        ViewBag.SupplierLists = await _mvcDropdown.GetSupplierDropdownAsync(null, true);

        return View(bankInOutOperationsDto);
    }

    public IActionResult Create()
    {
        return View();
    }

    [Permission(Permissions.BankInOut.Create)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [FromBody]BankInOutDto model)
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

        return Json(new { success = true, message = $"BankInOut {model.BankInOutId} Created Successfully" });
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


    [Permission(Permissions.BankInOut.Edit)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromBody]BankInOutDto model)
    {
        if (!ModelState.IsValid)
        {
            return Json(new { success = false, message = $"Invalid Data Provided" });

        }

        var result =
            await _service.UpdateAsync(model);

        if (!result)
        {
            return Json(new { success = false, message = $"Failed to Update BankInOut" });
        }

        return Json(new { success = true, message = $"BankInOut {model.BankInOutId} updated successfully for BankInOut Id {model.BankInOutId}." });
    }


    [Permission(Permissions.BankInOut.Delete)]
    [HttpPost]
    public async Task<IActionResult> Delete(int BankInOutId)
    {
        try
        {
            if (BankInOutId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid BankInOut. Please Contact Support."
                });
            }
            var result = await _service.DeleteAsync(BankInOutId);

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

    [Route("GetBankInOutById")]
    public async Task<IActionResult> getBankInOutById(int BankInOutId)
    {
        try
        {
            var BankInOut = await _service.GetByIdAsync(BankInOutId);
            return Json(new { success = true, message = "BankInOut rerieved Successfully", data = BankInOut });
        }
        catch (Exception)
        {

            throw;
        }
    }
}