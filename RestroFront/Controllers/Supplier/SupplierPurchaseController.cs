using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class SupplierPurchaseController : Controller
{
    private readonly ISupplierPurchaseService _service;
    private readonly MVCDropdownHelper _mvcDropdownHelper;
    public SupplierPurchaseController(
        ISupplierPurchaseService service, MVCDropdownHelper mvcDropdownHelper)
    {
        _service = service;
        _mvcDropdownHelper = mvcDropdownHelper;
    }

    public async Task<IActionResult> Index(
        int page = 1,
        string? search = null)
    {
        SupplierPurchaseOperationsDto supplierPurchaseOperationsDto = new SupplierPurchaseOperationsDto();
        var result =
            await _service.GetAllAsync(
                page,
                10,
                search);
        supplierPurchaseOperationsDto.SupplierPurchaseDtos = result.Items;
        ViewBag.Suppliers = await _mvcDropdownHelper.GetSupplierDropdownAsync(null, true);

        return View(supplierPurchaseOperationsDto);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        SupplierPurchaseDto model)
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

        return Json(new { success = true, message = $"SupplierPurchase {model.Description} Created Successfully" });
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
    public async Task<IActionResult> Edit(SupplierPurchaseDto model)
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

        return Json(new { success = true, message = $"SupplierPurchase {model.PurchaseNumber} updated successfully for SupplierPurchase Id {model.SupplierPurchaseId}." });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int SupplierPurchaseId)
    {
        try
        {
            if (SupplierPurchaseId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid SupplierPurchase. Please Contact Support."
                });
            }
            var result = await _service.DeleteAsync(SupplierPurchaseId);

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

    [Route("GetSupplierPurchaseById")]
    public async Task<IActionResult> getSupplierPurchaseById(int SupplierPurchaseid)
    {
        try
        {
            var SupplierPurchase = await _service.GetByIdAsync(SupplierPurchaseid);
            return Json(new { success = true, message = "SupplierPurchase rerieved Successfully", data = SupplierPurchase });
        }
        catch (Exception)
        {

            throw;
        }
    }
}