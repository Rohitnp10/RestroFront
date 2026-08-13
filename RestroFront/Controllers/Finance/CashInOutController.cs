using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestaurantManagementSystem.Web.Common;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class CashInOutController : Controller
{
    private readonly ICashInOutService _service;
    private readonly MVCDropdownHelper _mvcDropdown;

    public CashInOutController(
        ICashInOutService service, MVCDropdownHelper mvcDropdown)
    {
        _service = service;
        _mvcDropdown = mvcDropdown;
    }

    [Permission(Permissions.CashInOut.View)]
    public async Task<IActionResult> Index(
        int page = 1,
        string? search = null)
    {
        CashInOutOperationsDto cashInOutOperationsDto = new();
        CashInOutDto cashInOutDto = new();

        var result =
            await _service.GetAllAsync(
                page,
                10,
                search);

        cashInOutOperationsDto.CashInOutDtos = result.Items;
        cashInOutOperationsDto.CashInOutDto = cashInOutDto;

        ViewBag.BankLists = await _mvcDropdown.GetBankDropdownAsync(null,true);
        ViewBag.DebtorLists = await _mvcDropdown.GetDebtorDropdownAsync(null,true);
        ViewBag.SupplierLists = await _mvcDropdown.GetSupplierDropdownAsync(null,true);
        return View(cashInOutOperationsDto);
    }

    public IActionResult Create()
    {
        return View();
    }

    [Permission(Permissions.CashInOut.Create)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [FromBody] CashInOutDto model)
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

        return Json(new { success = true, message = $"CashInOut {model.CashInOutId} Created Successfully" });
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

    [Permission(Permissions.CashInOut.Edit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromBody] CashInOutDto model)
    {
        if (!ModelState.IsValid)
        {
            return Json(new { success = false, message = $"Invalid Data Provided" });
        }

        var result =
            await _service.UpdateAsync(model);

        if (!result)
        {
            TempData["Error"] = "Update failed.";
            return Json(new { success = false, message = $"Failed to Update Supplier" });
        }

        TempData["Success"] = "Updated successfully.";
        return Json(new { success = true, message = $"Supplier {model.CashInOutId} updated successfully for Bank Id {model.BankId}." });
    }



    [Permission(Permissions.CashInOut.Delete)]
    [HttpPost]
    public async Task<IActionResult> Delete(int CashInOutId)
    {
        try
        {
            if (CashInOutId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid CashInOut. Please Contact Support."
                });
            }
            var result = await _service.DeleteAsync(CashInOutId);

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

    [Route("GetCashInOutById")]
    public async Task<IActionResult> getCashInOutById(int CashInOutId)
    {
        try
        {
            var CashInOut = await _service.GetByIdAsync(CashInOutId);
            return Json(new { success = true, message = "CashInOut rerieved Successfully", data = CashInOut });
        }
        catch (Exception)
        {

            throw;
        }
    }
}