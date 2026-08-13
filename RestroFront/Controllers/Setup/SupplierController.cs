using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestaurantManagementSystem.Web.Common;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class SupplierController : Controller
{
    private readonly ISupplierService _service;
    private readonly ISettingService _settingService;

    public SupplierController(
        ISupplierService service, ISettingService settingService)
    {
        _service = service;
        _settingService = settingService;
    }


    [Permission(Permissions.Supplier.View)]
    public async Task<IActionResult> Index(int? SupplierId,int BranchId)
    {
        SupplierOperationsDto supplierOperationsDto = new();
        var result =
            await _service.GetSupplierSummaryReportAsync(
                SupplierId, BranchId);
                
        supplierOperationsDto.SupplierDtos = result;

        return View(supplierOperationsDto);
    }

    [Permission(Permissions.Supplier.Create)]
    public IActionResult Create()
    {
        return View();
    }


    [Permission(Permissions.Supplier.Create)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        SupplierDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }


        // Check If Name value Already Exists
        var duplicateCheck = await _settingService.CheckDuplicateAsync(
            tableName: "Supplier",
            columnName1: "SupplierName",
            value1: model.SupplierName,
            columnName2: "PhoneNumber",
            value2: model.PhoneNumber);

        if (duplicateCheck)
        {
            return Json(new { success = false, message = $"Supplier {model.SupplierName} Already Exists" });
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

        return Json(new { success = true, message = $"Supplier {model.SupplierName} Created Successfully" });
    }

    [Permission(Permissions.Supplier.Edit)]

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

    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public async Task<IActionResult> Edit(string model)
    //{
    //    try
    //    {
    //        var Supplier =
    //            JsonConvert.DeserializeObject<SupplierDto>(model);

    //        if (Supplier == null)
    //        {
    //            return Json(new
    //            {
    //                success = false,
    //                message = "Invalid data."
    //            });
    //        }

    //        Supplier.ModifiedBy =  User.Identity?.Name;

    //        Supplier.ModifiedDate =  DateTime.Now;

    //        var result =
    //            await _service.UpdateAsync(Supplier);

    //        if (!result)
    //        {
    //            return Json(new
    //            {
    //                success = false,
    //                message = "Update failed."
    //            });
    //        }

    //        return Json(new
    //        {
    //            success = true,
    //            message = "Menu Header updated successfully."
    //        });
    //    }
    //    catch (Exception ex)
    //    {
    //        return Json(new
    //        {
    //            success = false,
    //            message = ex.Message
    //        });
    //    }
    //}


    [Permission(Permissions.Supplier.Edit)]


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SupplierDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Check If Name value Already Exists
        var duplicateCheck = await _settingService.CheckDuplicateAsync(
            tableName: "Supplier",
            columnName1: "SupplierName",
            value1: model.SupplierName,
            columnName2: "PhoneNumber",
            value2: model.PhoneNumber,
            idColumnName: "SupplierId",
            excludeId: model.SupplierId);

        if (duplicateCheck)
        {
            return Json(new { success = false, message = $"Supplier {model.SupplierName} Already Exists" });
        }


        var result =
            await _service.UpdateAsync(model);

        if (!result)
        {
            TempData["Error"] = "Update failed.";
            return Json(new { success = false, message = $"Failed to Update Supplier" });
        }

        TempData["Success"] = "Updated successfully.";
        return Json(new { success = true, message = $"Supplier {model.SupplierName} updated successfully for Supplier Id {model.SupplierId}." });
    }



    [Permission(Permissions.Supplier.Delete)]

    [HttpPost]
    public async Task<IActionResult> Delete(int SupplierId)
    {
        try
        {
            if (SupplierId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid Supplier. Please Contact Support."
                });
            }
            var result = await _service.DeleteAsync(SupplierId);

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

    [Route("getSupplierById")]
    public async Task<IActionResult> getSupplierById(int SupplierId)
    {
        try
        {
            var Supplier = await _service.GetByIdAsync(SupplierId);
            return Json(new { success = true, message = "Supplier rerieved Successfully", data = Supplier });
        }
        catch (Exception)
        {

            throw;
        }
    }

    [HttpGet]
    [Route("GetSupplierTransactionHistory")]
    public async Task<IActionResult> GetSupplierTransactionHistory(int SupplierId,
    int branchId,
    DateTime? fromDate,
    DateTime? toDate)
    {
        try
        {
            var result = await _service.GetSupplierHistoryReportAsync(SupplierId, branchId, fromDate, toDate);
            return Json(new { success = true, message = "Suppliers transacions retrieved successfully.", data = result });
        }
        catch (Exception)
        {
            throw;
        }
    }


}