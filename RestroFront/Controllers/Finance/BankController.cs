using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Helpers;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class BankController : Controller
{
    private readonly IBankService _service;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ISettingService _settingService;

    public BankController(
        IBankService service, IHttpContextAccessor httpContextAccessor, ISettingService settingService)
    {
        _service = service;
        _httpContextAccessor = httpContextAccessor;
        _settingService = settingService;
    }

    [Permission(Permissions.Bank.View)]
    public async Task<IActionResult> Index(
        int? BankId,
        int BranchId)
    {
        BankOperationsDto bankOperationsDto = new();
        var result =
            await _service.GetAllBanksAsync(
                BankId,
                BranchId
                );
        bankOperationsDto.BankDtos = result;

        return View(bankOperationsDto);
    }

    public IActionResult Create()
    {
        return View();
    }

    [Permission(Permissions.Bank.Create)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        BankDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Check If Name value Already Exists
        var duplicateCheck = await _settingService.CheckDuplicateAsync(
            tableName: "Bank",
            columnName1: "BankName",
            value1: model.BankName);

        if (duplicateCheck)
        {
            return Json(new { success = false, message = $"Bank {model.BankName} Already Exists" });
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

        return Json(new { success = true, message = $"Bank {model.UserId} Created Successfully" });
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

    [Permission(Permissions.Bank.Edit)]


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(BankDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Check If Name value Already Exists
        var duplicateCheck = await _settingService.CheckDuplicateAsync(
            tableName: "Bank",
            columnName1: "BankName",
            value1: model.BankName,
            idColumnName: "BankId",
            excludeId: model.BankId);

        if (duplicateCheck)
        {
            return Json(new { success = false, message = $"Bank {model.BankName} Already Exists" });
        }


        var result =
            await _service.UpdateAsync(model);

        if (!result)
        {
            TempData["Error"] = "Update failed.";
            return Json(new { success = false, message = $"Failed to Update Supplier" });
        }

        TempData["Success"] = "Updated successfully.";
        return Json(new { success = true, message = $"Supplier {model.BankName} updated successfully for Supplier Id {model.BankId}." });
    }


    [Permission(Permissions.Bank.Delete)]

    [HttpPost]
    public async Task<IActionResult> Delete(int BankId)
    {
        try
        {
            if (BankId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid Bank. Please Contact Support."
                });
            }

            //Check If Bank Exists in CashInOut or BankInOut
            var existsInCashInOut = await _service.CheckBankExistsInCashInOutByBankId(BankId, SessionHelper.GetBranchId(_httpContextAccessor));
            if (existsInCashInOut)
            {
                return Json(new
                {
                    success = false,
                    message = "Bank exists in Cash In/Out. Cannot delete."
                });
            }

            //Check If Bank Exists in BankInOut
            var existsInBankInOut = await _service.CheckBankExistsInBankInOutByBankId(BankId, SessionHelper.GetBranchId(_httpContextAccessor));
            if (existsInBankInOut)
            {
                return Json(new
                {
                    success = false,
                    message = "Bank exists in Bank In/Out. Cannot delete."
                });
            }

            var result = await _service.DeleteAsync(BankId);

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

    [Route("GetBankById")]
    public async Task<IActionResult> getBankById(int BankId)
    {
        try
        {
            var Bank = await _service.GetByIdAsync(BankId);
            return Json(new { success = true, message = "Bank rerieved Successfully", data = Bank });
        }
        catch (Exception)
        {

            throw;
        }
    }

    [HttpGet]
    [Route("GetBankTransactionHistory")]
    public async Task<IActionResult> GetBankTransactionHistory(int BankId,
    int? branchId,
    DateTime? fromDate,
    DateTime? toDate)
    {
        try
        {
            var result = await _service.GetBankTransactionHistoryAsync(BankId, branchId, fromDate, toDate);
            return Json(new { success = true, message = "Bank transacions retrieved successfully.", data = result });
        }
        catch (Exception)
        {
            throw;
        }
    }

}