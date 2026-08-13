using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestaurantManagementSystem.Application.DTOs.Printer;
using RestaurantManagementSystem.Web.Common;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class PrinterController : Controller
{
    private readonly IPrinterService _service;
    private readonly MVCDropdownHelper _mVCDropdownHelper;
    private readonly ISettingService _settingService;

    public PrinterController(
        IPrinterService service, MVCDropdownHelper mVCDropdownHelper, ISettingService settingService)
    {
        _service = service;
        _mVCDropdownHelper = mVCDropdownHelper;
        _settingService = settingService;
    }

    [Permission(Permissions.Printer.View)]
    public async Task<IActionResult> Index(
        int page = 1,
        string? search = null)
    {
        PrinterOperationsDto printerOperationsDto = new PrinterOperationsDto();

        var result =
            await _service.GetAllAsync(
                page,
                10,
                search);
        printerOperationsDto.PrinterDtos = result.Items;
        printerOperationsDto.PrinterDto = new PrinterDto();

        var printersStatus = await _service.getPrinterStatus();

        if(printersStatus is not null  && printersStatus.Count > 0)
        {
            foreach (var printer in printersStatus)
            {
                foreach (var p in printerOperationsDto.PrinterDtos)
                {
                    if(printer.PrinterId == p.PrinterId)
                    {
                        p.Status = printer.StatusLabel;
                    }
                }
            }
        }
        


        ViewBag.Outlets = await _mVCDropdownHelper.GetOutletDropdownAsync(null,true);
        ViewBag.TokenTypes = await _mVCDropdownHelper.GetTokenTypeDropdownAsync(null,true);

        return View(printerOperationsDto);
    }

    [Permission(Permissions.Printer.Create)]
    public IActionResult Create()
    {
        return View();
    }



    [Permission(Permissions.Printer.Create)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] PrinterDto model)
    {
        if (!ModelState.IsValid)
        {
            return Json(new { success = false, message = "Invalid data" });
        }

        // Check If Name value Already Exists
        var duplicateCheck = await _settingService.CheckDuplicateAsync(
            tableName: "Printer",
            columnName1: "Name",
            value1: model.Name);

        if (duplicateCheck)
        {
            return Json(new { success = false, message = $"Printer {model.Name} Already Exists" });
        }

        var result = await _service.CreateAsync(model);

        if (!result)
        {
            return Json(new { success = false, message = "Printer failed to create" });
        }

        TempData["Success"] = "Printer created successfully.";
        return Json(new { success = true, message = $"Printer {model.Name} created successfully" });
    }


    [Permission(Permissions.Printer.Edit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromBody] PrinterDto model)
    {
        if (!ModelState.IsValid)
        {
            // Was `return View(model)` - wrong for an endpoint the JS always expects JSON
            // back from. With ModelState effectively always valid anyway (PrinterDto has
            // no [Required] attributes), this branch rarely fired, but it was the wrong
            // shape whenever it did.
            return Json(new { success = false, message = "Invalid data" });
        }

        // Check If Name value Already Exists
        var duplicateCheck = await _settingService.CheckDuplicateAsync(
            tableName: "Printer",
            columnName1: "Name",
            value1: model.Name,
            idColumnName: "PrinterId",
            excludeId: model.PrinterId);

        if (duplicateCheck)
        {
            return Json(new { success = false, message = $"Printer {model.Name} Already Exists" });
        }


        var result = await _service.UpdateAsync(model);

        if (!result)
        {
            TempData["Error"] = "Update failed.";
            return Json(new { success = false, message = "Failed to update printer" });
        }

        TempData["Success"] = "Updated successfully.";
        return Json(new { success = true, message = $"Printer {model.Name} updated successfully (Printer Id {model.PrinterId})." });
    }


    [Permission(Permissions.Printer.Delete)]
    [HttpPost]
    public async Task<IActionResult> Delete(int PrinterId)
    {
        try
        {
            if (PrinterId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid Printer. Please Contact Support."
                });
            }
            var result = await _service.DeleteAsync(PrinterId);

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

    [Route("GetPrinterById")]
    public async Task<IActionResult> getPrinterById(int PrinterId)
    {
        try
        {
            var Printer = await _service.GetByIdAsync(PrinterId);
            return Json(new { success = true, message = "Printer rerieved Successfully", data = Printer });
        }
        catch (Exception)
        {

            throw;
        }
    }
}