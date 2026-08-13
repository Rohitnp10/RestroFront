using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Services.Implementations;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class ExpenseController : Controller
{
    private readonly IExpenseService _service;
    private readonly IDateConversionService _dateConversionService;
    private readonly MVCDropdownHelper _mvcDropdownHelper;

    public ExpenseController(
        IExpenseService service, MVCDropdownHelper mvcDropdownHelper, IDateConversionService dateConversionService)
    {
        _service = service;
        _mvcDropdownHelper = mvcDropdownHelper;
        _dateConversionService = dateConversionService;
    }

    [Permission(Permissions.Expense.View)]
    public async Task<IActionResult> Index(
        int page = 1,
        string? search = null)
    {
        ExpenseOperationsDto expenseOperationsDto = new();

        var result =
            await _service.GetAllAsync(
                page,
                10,
                search);
        expenseOperationsDto.ExpenseDtos = result.Items;
        ViewBag.Suppliers = await _mvcDropdownHelper.GetSupplierDropdownAsync(null,true);
        return View(expenseOperationsDto);
    }


    [Permission(Permissions.Expense.Create)]
    public IActionResult Create()
    {
        return View();
    }


    [Permission(Permissions.Expense.Create)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        ExpenseDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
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

        return Json(new { success = true, message = $"Expense {model.Title} Created Successfully" });
    }


    [Permission(Permissions.Expense.Edit)]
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


    [Permission(Permissions.Expense.Edit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ExpenseDto model)
    {
        if (!ModelState.IsValid)
        {
            return Json(new { success = false, message = $"Failed to Update Expense" });

        }

        var result =
            await _service.UpdateAsync(model);

        if (!result)
        {
            TempData["Error"] = "Update failed.";
            return Json(new { success = false, message = $"Failed to Update Expense" });
        }

        TempData["Success"] = "Updated successfully.";
        return Json(new { success = true, message = $"Expense {model.ExpenseNumber} updated successfully for Expense Id {model.ExpenseId}." });
    }


    [Permission(Permissions.Expense.Delete)]
    [HttpPost]
    public async Task<IActionResult> Delete(int ExpenseId)
    {
        try
        {
            if (ExpenseId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid Expense. Please Contact Support."
                });
            }
            var result = await _service.DeleteAsync(ExpenseId);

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

    [Route("getExpenseById")]
    public async Task<IActionResult> getExpenseById(int ExpenseId)
    {
        try
        {
            var Expense = await _service.GetByIdAsync(ExpenseId);
            return Json(new { success = true, message = "Expense rerieved Successfully", data = Expense });
        }
        catch (Exception)
        {

            throw;
        }
    }
}