using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Services.Implementations;
using RestroFront.Helpers;
using RestroFront.Interfaces.Bill;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Bill;
using RestroFront.Models.Enums;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]
public class BillController : Controller
{
    private readonly IBillService _service;
    private readonly IOrderService _orderService;
    private readonly ITableService _tableService;
    private readonly INumberSequenceService _numbersequence;
    private readonly IDateConversionService _dateConversionService;
    private readonly IBillPreviewService _billPreviewService;
    public BillController(
        IBillService service, IOrderService orderService, ITableService tableService, INumberSequenceService numbersequence, IDateConversionService dateConversionService, IBillPreviewService billPreviewService)
    {
        _service = service;
        _orderService = orderService;
        _tableService = tableService;
        _numbersequence = numbersequence;
        _dateConversionService = dateConversionService;
        _billPreviewService = billPreviewService;
    }

    [Permission(Permissions.Bill.View)]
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

    public IActionResult Create()
    {
        return View();
    }

    [Permission(Permissions.Bill.Create)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [FromBody] BillDto model)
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
            return Json(new { success = false, message = $"Error Occured While Saving Bill" });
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

        var result = await _service.CreateAsync(model);
        if (result.Success)
        {
            return Json(new { success = true, message = $"Bill {model.BillNo} Created Successfully" });
        }
        if (!result.Success)
        {
            return Json(new { success = false, message = $"Error Occured While Saving Bill" });

        }

        return Json(new { success = false, message = $"Error Occured While Saving Bill" });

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

    [Permission(Permissions.Bill.Edit)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        BillDto model)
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

        return Json(new { success = true, message = $"Bill {model.BillNo} Updated Successfully of Id:{model.BillId}" });

    }


    [Permission(Permissions.Bill.Delete)]
    [HttpPost]
    public async Task<IActionResult> Delete(int BillId)
    {
        try
        {
            if (BillId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid Bill. Please Contact Support."
                });
            }
            var result = await _service.DeleteAsync(BillId);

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


    public async Task<IActionResult> getBillById(int id)
    {
        try
        {
            var Bill = await _service.GetByIdAsync(id);
            return Json(new { success = true, message = "Bill rerieved Successfully", data = Bill });
        }
        catch (Exception)
        {

            throw;
        }
    }



    [HttpPost]
    [Route("PayBillandSplitOrder")]
    public async Task<IActionResult> PayBillandSplitOrder([FromBody] BillSplitOrderDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
        .SelectMany(v => v.Errors)
        .Select(e => e.ErrorMessage)
        .ToList();

                return Json(new
                {
                    success = false,
                    message = "Invalid data provided",
                    errors = errors
                });
                //return Json(new { success = false, message = "Invalid data provided" });
            }
            var parentOrder = await _orderService.GetByIdAsync(dto.ParentOrderId);
            if (parentOrder is not null)
            {
                var discountamount = parentOrder.OrdersDiscountAmount;
                if (discountamount > 0)
                {
                    return Json(new { success = false, message = "This Item Cannot Be Splited. It has Discount Amount" });
                }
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
            dto.Bill.FiscalYear = nepaliDate.FiscalYear;
            dto.Bill.NepaliDate = nepaliDate.BSYear.ToString() + '.' + nepaliDate.BSMonth + '.' + nepaliDate.BSDay;

            var splitOrderandcreateBill = await _service.SplitOrderandCreateBill(dto);
            if (splitOrderandcreateBill.Success)
            {
                return Json(new { success = true, message = "Bill paid and order split successfully" });
            }
            return Json(new { success = false, message = "Failed to pay bill and split order" });

        }
        catch (Exception)
        {

            throw;
        }
    }

    [HttpGet("BillPreview/Print/{orderId:int}")]
    public async Task<IActionResult> Print(int orderId)
    {
        var data = await _billPreviewService.GetPreviewAsync(orderId);
        if (data == null) return NotFound();
        return View("~/Views/BillPreview/_BillPreview80mm.cshtml", data);
    }





}