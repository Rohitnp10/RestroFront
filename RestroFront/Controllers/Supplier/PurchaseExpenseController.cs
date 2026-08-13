using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestaurantManagementSystem.Web.Common;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;
using static RestaurantManagementSystem.Web.Common.Permissions;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class PurchaseExpenseController : Controller
{
    private readonly IPurchaseExpenseService _service;
    private readonly MVCDropdownHelper _mvcDropdownHelper;

    public PurchaseExpenseController(
        IPurchaseExpenseService service, MVCDropdownHelper mvcDropdownHelper)
    {
        _service = service;
        _mvcDropdownHelper = mvcDropdownHelper;
    }


    [Permission(Permissions.PurchaseExpense.View)]
    public async Task<IActionResult> Index(
     DateOnly? fromDate = null,
     DateOnly? toDate = null,
     int? SupplierId = null,
     string? userId = null)
    {
        fromDate ??= DateOnly.FromDateTime(DateTime.Today);
        toDate ??= DateOnly.FromDateTime(DateTime.Today);

        var purchaseExpenseOperationsDto = new PurchaseExpenseOperationsDto
        {
            FromDate = fromDate,
            ToDate = toDate,
            UserId = userId
        };

        var result = await _service.GetAllAsync(
            fromDate,
            toDate,
            SupplierId,
            userId);

        purchaseExpenseOperationsDto.PurchaseExpenseDtos = result.Items;

        ViewBag.Suppliers =
            await _mvcDropdownHelper.GetSupplierDropdownAsync(null, true);

        ViewBag.Users =
            await _mvcDropdownHelper.GetStaffDropdownAsync(null, true);

        return View(purchaseExpenseOperationsDto);
    }
    //public async Task<IActionResult> Index(
    //    int page = 1,
    //    string? search = null)
    //{
    //    PurchaseExpenseOperationsDto PurchaseExpenseOperationsDto = new PurchaseExpenseOperationsDto();
    //    PurchaseExpenseDto purchaseExpenseDto = new();
    //    var result =
    //        await _service.GetAllAsync(
    //            page,
    //            10,
    //            search);
    //    PurchaseExpenseOperationsDto.PurchaseExpenseDtos = result.Items;
    //    PurchaseExpenseOperationsDto.PurchaseExpenseDto = purchaseExpenseDto;
    //    ViewBag.Suppliers = await _mvcDropdownHelper.GetSupplierDropdownAsync(null, true);

    //    return View(PurchaseExpenseOperationsDto);
    //}


    [Permission(Permissions.PurchaseExpense.Create)]
    public IActionResult Create()
    {
        return View();
    }



    [Permission(Permissions.PurchaseExpense.Create)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        PurchaseExpenseDto model)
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

        return Json(new { success = true, message = $"PurchaseExpense {model.Description} Created Successfully" });
    }



    [Permission(Permissions.PurchaseExpense.Edit)]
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


    [Permission(Permissions.PurchaseExpense.Edit)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(PurchaseExpenseDto model)
    {
        if (!ModelState.IsValid)
        {
            return Json(new { success = false, message = $"Failed to Update SupplierPurchase" });

        }

        var result =
            await _service.UpdateAsync(model);

        if (!result)
        {
            return Json(new { success = false, message = $"Failed to Update SupplierPurchase" });
        }

        return Json(new { success = true, message = $"SupplierPurchase {model.ExpenseNumber} updated successfully for SupplierPurchase Id {model.PurchaseExpenseId}." });
    }



    [Permission(Permissions.PurchaseExpense.Delete)]

    [HttpPost]
    public async Task<IActionResult> Delete(int PurchaseExpenseId)
    {
        try
        {
            if (PurchaseExpenseId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid PurchaseExpense. Please Contact Support."
                });
            }
            var result = await _service.DeleteAsync(PurchaseExpenseId);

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


    [Route("GetPurchaseExpenseById")]
    public async Task<IActionResult> getPurchaseExpenseById(int PurchaseExpenseId)
    {
        try
        {
            var PurchaseExpense = await _service.GetByIdAsync(PurchaseExpenseId);
            return Json(new { success = true, message = "PurchaseExpense rerieved Successfully", data = PurchaseExpense });
        }
        catch (Exception)
        {

            throw;
        }
    }
}