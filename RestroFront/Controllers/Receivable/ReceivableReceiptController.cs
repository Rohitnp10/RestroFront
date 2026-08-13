using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Services.Implementations;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.Enums;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]
public class ReceivableReceiptController : Controller
{
    private readonly IReceivableReceiptService _service;
    private readonly IOrderService _orderService;
    private readonly ITableService _tableService;
    private readonly INumberSequenceService _numbersequence;
    private readonly IDateConversionService _dateConversionService;
    public ReceivableReceiptController(
        IReceivableReceiptService service, IOrderService orderService, ITableService tableService, INumberSequenceService numbersequence, IDateConversionService dateConversionService)
    {
        _service = service;
        _orderService = orderService;
        _tableService = tableService;
        _numbersequence = numbersequence;
        _dateConversionService = dateConversionService;
    }

    [Permission(Permissions.ReceivableReceipt.View)]
    public async Task<IActionResult> Index(
        int page = 1,
        string? search = null)
    {
        var result =
            await _service.GetAllAsync(
                page,
                10,
                search);

        return View(result);
    }

    [Permission(Permissions.ReceivableReceipt.Create)]
    public IActionResult Create()
    {
        return View();
    }

    [Permission(Permissions.ReceivableReceipt.Create)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [FromBody] ReceivableReceiptDto model)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .Select(x => new
                {
                    Field = x.Key,
                    Errors = x.Value!.Errors.Select(e => e.ErrorMessage).ToList()
                });

            return Json(new
            {
                success = false,
                message = "Validation failed.",
                errors
            });
        }

        if (!ModelState.IsValid)
        {
            return Json(new { success = false, message = $"Error Occured While Saving ReceivableReceipt" });
        }

        //Date Conversion
        var nepaliDate = await _dateConversionService.GetDateConversionAsync(DateTime.Today.Date);
        if (nepaliDate is null)
        {
            return Json(new
            {
                success = false,
                message = "Error Occured in Date Converstion. Please Contact System Administrator"
            });
        }
        model.FiscalYear = nepaliDate.FiscalYear;
        model.NepaliDate = nepaliDate.BSYear.ToString() + '.' + nepaliDate.BSMonth + '.' + nepaliDate.BSDay;


        var result =  await _service.CreateAsync(model);
        if (result.Success)
        {
            return Json(new { success = true, message = $"ReceivableReceipt {model.ReceiptNo} Created Successfully" });
        }
        if (!result.Success)
        {
            return Json(new { success = false, message = $"Error Occured While Saving ReceivableReceipt" });

        }

        return Json(new { success = false, message = $"Error Occured While Saving ReceivableReceipt" });

    }

    [Permission(Permissions.ReceivableReceipt.Edit)]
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

    [Permission(Permissions.ReceivableReceipt.Edit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        ReceivableReceiptDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _service.UpdateAsync(model);

        if (!result)
        {
            TempData["Error"] =
                "Update failed.";

            return View(model);
        }

        TempData["Success"] =
            "Updated successfully.";

        return Json(new { success = true, message = $"ReceivableReceipt {model.ReceiptNo} Updated Successfully of Id:{model.ReceivableReceiptId}" });

    }


    [Permission(Permissions.ReceivableReceipt.Delete)]
    [HttpPost]
    public async Task<IActionResult> Delete(int ReceivableReceiptId)
    {
        try
        {
            if (ReceivableReceiptId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid ReceivableReceipt. Please Contact Support."
                });
            }
            var result = await _service.DeleteAsync(ReceivableReceiptId);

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


    public async Task<IActionResult> getReceivableReceiptById(int id)
    {
        try
        {
            var ReceivableReceipt = await _service.GetByIdAsync(id);
            return Json(new { success = true, message = "ReceivableReceipt rerieved Successfully", data = ReceivableReceipt });
        }
        catch (Exception)
        {

            throw;
        }
    }


}