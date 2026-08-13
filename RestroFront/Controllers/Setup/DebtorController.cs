using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Helpers;
using RestaurantManagementSystem.Web.Services.Implementations;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class DebtorController : Controller
{
    private readonly IDebtorService _service;
    private readonly MVCDropdownHelper _helper;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IBillService _billService;
    private readonly IAdvanceReceiptService _advanceReceiptService;
    private readonly ISettingService _settingService;

    public DebtorController(
        IDebtorService service, MVCDropdownHelper helper, IBillService billService, IHttpContextAccessor httpContextAccessor, IAdvanceReceiptService advanceReceiptService, ISettingService settingService)
    {
        _service = service;
        _helper = helper;
        _billService = billService;
        _httpContextAccessor = httpContextAccessor;
        _advanceReceiptService = advanceReceiptService;
        _settingService = settingService;
    }

    [Permission(Permissions.Debtor.View)]
    public async Task<IActionResult> Index(
               int? debtorId,
        int? branchId,
        int? paymentOptionId)
    {
        try
        {
            DebtorOperationsDto DebtorOperationsDto = new();

            var result = await _service.GetDebtorBalanceAsync(
               debtorId,
               branchId,
               paymentOptionId);

            DebtorOperationsDto.DebtorBalanceDto = result;
            return View(DebtorOperationsDto);
        }
        catch (Exception)
        {

            throw;
        }
    }

    [Permission(Permissions.Debtor.Create)]
    public async Task<IActionResult> Create()
    {
        try
        {
            ViewBag.Outlets = await _helper.GetOutletDropdownAsync(null, true);
            return View();
        }
        catch (Exception)
        {

            throw;
        }
    }

    [Permission(Permissions.Debtor.Create)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DebtorDto model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check If Name value Already Exists
            var duplicateCheck = await _settingService.CheckDuplicateAsync(
                tableName: "Debtor",
                columnName1: "Name",
                value1: model.Name,
                columnName2: "ContactNumber",
                value2: model.ContactNumber);

            if (duplicateCheck)
            {
                return Json(new { success = false, message = $"Debtor {model.Name} Already Exists" });
            }

            var result =
                await _service.CreateAsync(model);

            if (!result)
            {
                TempData["Error"] =
                    "Failed to create Debtor header.";

                return Json(new { success = false, message = $"Failed to Create Debtor" });
            }

            TempData["Success"] =
                "Debtor Header created successfully.";

            return Json(new { success = true, message = $"Debtor {model.Name} Header created successfully." });
        }
        catch (Exception)
        {

            throw;
        }
    }


    [Permission(Permissions.Debtor.Edit)]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {

            ViewBag.Outlets = await _helper.GetOutletDropdownAsync(null, true);
            var data = await _service.GetByIdAsync(id);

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

    [Permission(Permissions.Debtor.Edit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(DebtorDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Check If Name value Already Exists
        var duplicateCheck = await _settingService.CheckDuplicateAsync(
            tableName: "Debtor",
            columnName1: "Name",
            value1: model.Name,
            columnName2: "ContactNumber",
            value2: model.ContactNumber,
            idColumnName: "DebtorId",
            excludeId: model.DebtorId);

        // Check If Name value Already Exists

        if (duplicateCheck)
        {
            return Json(new { success = false, message = $"Debtor {model.Name} Already Exists" });
        }

        var result =
            await _service.UpdateAsync(model);

        if (!result)
        {
            TempData["Error"] = "Update failed.";
            return Json(new { success = false, message = $"Failed to Update Debtor" });
        }

        TempData["Success"] = "Updated successfully.";
        return Json(new { success = true, message = $"Debtor {model.Name} updated successfully for Debtor Id {model.DebtorId}." });
    }



    [Permission(Permissions.Debtor.Delete)]
    [HttpPost]
    public async Task<IActionResult> Delete(int DebtorId)
    {
        try
        {

            if (DebtorId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid Staff. Please Contact Support."
                });
            }


            //Debtor BillDetails
            var debtorBillDetail = await _billService.CheckIfBillPaymentDetailExistsByDebtorId(DebtorId, SessionHelper.GetBranchId(_httpContextAccessor));

            if (debtorBillDetail)
            {
                return Json(new { success = false, message = "Cannot Delete Debtor. BillDetails Exists" });
            }

            //Checking AdvancePayment By Debtor
            var debtorAdvancePayment = await _advanceReceiptService.CheckIfAdvanceReceiptExistsByDebtorId(DebtorId, SessionHelper.GetBranchId(_httpContextAccessor));
            if (debtorAdvancePayment)
            {
                return Json(new { success = false, message = "Cannot Delete Debtor. Advance Payment Exists" });
            }

            var result = await _service.DeleteAsync(DebtorId);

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

    [HttpGet]
    [Route("GetAllDebtors")]
    public async Task<IActionResult> GetAllDebtors()
    {
        try
        {
            var result = await _service.GetAllAsync();
            return Json(new { success = true, message = "Debtors retrieved successfully.", data = result });
        }
        catch (Exception)
        {
            throw;
        }
    }

    [HttpGet]
    [Route("GetDebtorById")]
    public async Task<IActionResult> GetDebtorById(int DebtorId)
    {
        try
        {
            var result = await _service.GetByIdAsync(DebtorId);
            return Json(new { success = true, message = "Debtors retrieved successfully.", data = result });
        }
        catch (Exception)
        {
            throw;
        }
    }



    [HttpGet]
    [Route("GetDebtorTransactionHistory")]
    public async Task<IActionResult> GetDebtorTransactionHistory(int DebtorId,
        int? branchId,
        DateTime? fromDate,
        DateTime? toDate,
        int? paymentOptionId)
    {
        try
        {
            var result = await _service.GetDebtorTransactionHistoryAsync(DebtorId, branchId, fromDate, toDate, paymentOptionId);
            return Json(new { success = true, message = "Debtors transacions retrieved successfully.", data = result });
        }
        catch (Exception)
        {
            throw;
        }
    }





}