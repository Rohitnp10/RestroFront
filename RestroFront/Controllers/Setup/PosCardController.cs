using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Helpers;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class PosCardController : Controller
{
    private readonly IPosCardService _service;
    private readonly IBillService _billService;
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly ISettingService _settingService;

    public PosCardController(
        IPosCardService service, IBillService billService, IHttpContextAccessor contextAccessor, ISettingService settingService)
    {
        _service = service;
        _billService = billService;
        _contextAccessor = contextAccessor;
        _settingService = settingService;
    }


    [Permission(Permissions.PosCard.View)]
    public async Task<IActionResult> Index(
        int page = 1,
        string? search = null)
    {
        PosCardOperationsDto posCardOperations = new();
        var result =
            await _service.GetAllAsync(
                page,
                10,
                search);
        posCardOperations.PosCardDtos = result.Items;

        return View(posCardOperations);
    }


    [Permission(Permissions.PosCard.Create)]
    public IActionResult Create()
    {
        return View();
    }


    [Permission(Permissions.PosCard.Create)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        PosCardDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Check If Name value Already Exists
        var duplicateCheck = await _settingService.CheckDuplicateAsync(
            tableName: "PosCard",
            columnName1: "Name",
            value1: model.Name);

        if (duplicateCheck)
        {
            return Json(new { success = false, message = $"PosCard {model.Name} Already Exists" });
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

        return Json(new { success = true, message = $"PosCard {model.Name} Created Successfully" });
    }

    [Permission(Permissions.PosCard.Edit)]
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


    [Permission(Permissions.PosCard.Edit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(PosCardDto model)
    {
        if (!ModelState.IsValid)
        {
            return Json(new { success = false, message = $"Failed to Update PosCard" });

        }

        // Check If Name value Already Exists
        var duplicateCheck = await _settingService.CheckDuplicateAsync(
            tableName: "PosCard",
            columnName1: "Name",
            value1: model.Name,
            idColumnName: "PosCardId",
            excludeId: model.PosCardId);

        if (duplicateCheck)
        {
            return Json(new { success = false, message = $"PosCard {model.Name} Already Exists" });
        }

        var result =
            await _service.UpdateAsync(model);

        if (!result)
        {
            TempData["Error"] = "Update failed.";
            return Json(new { success = false, message = $"Failed to Update PosCard" });
        }

        TempData["Success"] = "Updated successfully.";
        return Json(new { success = true, message = $"PosCard {model.Name} updated successfully for PosCard Id {model.PosCardId}." });
    }

    [Permission(Permissions.PosCard.Delete)]
    [HttpPost]
    public async Task<IActionResult> Delete(int PosCardId)
    {
        try
        {
            if (PosCardId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid PosCard. Please Contact Support."
                });
            }

            //Check Poscard Detail in Bills
            var posCardDetail = await _billService.CheckIfBillPaymentDetailExistsByPosCardId(PosCardId, SessionHelper.GetBranchId(_contextAccessor));
            if(posCardDetail)
            {
                return Json(new
                {
                    success = false,
                    message = "This PosCard is used in Bill Payment. You cannot delete this PosCard."
                });
            }
            var result = await _service.DeleteAsync(PosCardId);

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

    [Route("GetPosCardById")]
    public async Task<IActionResult> getPosCardById(int PosCardId)
    {
        try
        {
            var PosCard = await _service.GetByIdAsync(PosCardId);
            return Json(new { success = true, message = "PosCard rerieved Successfully", data = PosCard });
        }
        catch (Exception)
        {

            throw;
        }
    }

    [Route("GetAllPosCards")]
    public async Task<IActionResult> GetAllPosCards()
    {
        try
        {
            var PosCard = await _service.GetAllAsync();
            return Json(new { success = true, message = "PosCard rerieved Successfully", data = PosCard });
        }
        catch (Exception)
        {

            throw;
        }
    }


}