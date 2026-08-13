using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Services.Implementations;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class OpeningBalanceController : Controller
{
    private readonly IOpeningBalanceService _service;
    private readonly IDateConversionService _dateConversionService;

    public OpeningBalanceController(
        IOpeningBalanceService service, IDateConversionService dateConversionService)
    {
        _service = service;
        _dateConversionService = dateConversionService;
    }


    [Permission(Permissions.OpeningBalance.View)]
    public async Task<IActionResult> Index(
        int page = 1,
        string? search = null)
    {
        OpeningBalanceOperationsDto openingBalanceOperationsDto = new();
        var result =
            await _service.GetAllAsync(
                page,
                10,
                search);
        openingBalanceOperationsDto.OpeningBalance = result.Items;

        return View(openingBalanceOperationsDto);
    }


    [Permission(Permissions.OpeningBalance.Create)]
    public IActionResult Create()
    {
        return View();
    }



    [Permission(Permissions.OpeningBalance.Create)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        OpeningBalanceDto model)
    {
        if (!ModelState.IsValid)
        {
            return Json(new { success = false, message = "Model Validation Error Occured " });
        }

        //Check If Any OpeningBalance Exists
        var openingBalance = await _service.GetAllAsync();
        if(openingBalance.Items.Count() > 0)
        {
            return Json(new { success = false, message = "Opening Balance Has been Already Added " });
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

        return Json(new { success = true, message = $"OpeningBalance {model.Amount} Created Successfully" });
    }

    
    [Permission(Permissions.OpeningBalance.Edit)]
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
    //        var OpeningBalance =
    //            JsonConvert.DeserializeObject<OpeningBalanceDto>(model);

    //        if (OpeningBalance == null)
    //        {
    //            return Json(new
    //            {
    //                success = false,
    //                message = "Invalid data."
    //            });
    //        }

    //        OpeningBalance.ModifiedBy =  User.Identity?.Name;

    //        OpeningBalance.ModifiedDate =  DateTime.Now;

    //        var result =
    //            await _service.UpdateAsync(OpeningBalance);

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


    [Permission(Permissions.OpeningBalance.Edit)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(OpeningBalanceDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result =
            await _service.UpdateAsync(model);

        if (!result)
        {
            TempData["Error"] = "Update failed.";
            return Json(new { success = false, message = $"Failed to Update Debtor" });
        }

        TempData["Success"] = "Updated successfully.";
        return Json(new { success = true, message = $"OpeningBalance {model.Amount} updated successfully for OpeningBalance Id {model.OpeningBalanceId}." });
    }



    [Permission(Permissions.OpeningBalance.Delete)]

    [HttpPost]
    public async Task<IActionResult> Delete(int OpeningBalanceId)
    {
        try
        {
            if (OpeningBalanceId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid OpeningBalance. Please Contact Support."
                });
            }
            var result = await _service.DeleteAsync(OpeningBalanceId);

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

    [Route("getOpeningBalanceById")]
    public async Task<IActionResult> getOpeningBalanceById(int OpeningBalanceId)
    {
        try
        {
            var OpeningBalance = await _service.GetByIdAsync(OpeningBalanceId);
            return Json(new { success = true, message = "OpeningBalance rerieved Successfully", data = OpeningBalance });
        }
        catch (Exception)
        {

            throw;
        }
    }
}