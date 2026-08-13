using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class BillPrintHistoryController : Controller
{
    private readonly IBillPrintHistoryService _service;

    public BillPrintHistoryController(
        IBillPrintHistoryService service)
    {
        _service = service;
    }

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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        BillPrintHistoryDto model)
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

        return Json(new { success = true, message = $"BillPrintHistory {model.PrintNo} Created Successfully" });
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
    public async Task<IActionResult> Edit(string model)
    {
        try
        {
            var BillPrintHistory =
                JsonConvert.DeserializeObject<BillPrintHistoryDto>(model);

            if (BillPrintHistory == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid data."
                });
            }

            BillPrintHistory.ModifiedBy =  User.Identity?.Name;

            BillPrintHistory.ModifiedDate =  DateTime.Now;

            var result =
                await _service.UpdateAsync(BillPrintHistory);

            if (!result)
            {
                return Json(new
                {
                    success = false,
                    message = "Update failed."
                });
            }

            return Json(new
            {
                success = true,
                message = "Menu Header updated successfully."
            });
        }
        catch (Exception ex)
        {
            return Json(new
            {
                success = false,
                message = ex.Message
            });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int BillPrintHistoryId)
    {
        try
        {
            if (BillPrintHistoryId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid BillPrintHistory. Please Contact Support."
                });
            }
            var result = await _service.DeleteAsync(BillPrintHistoryId);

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


    public async Task<IActionResult> getBillPrintHistoryById(int id)
    {
        try
        {
            var BillPrintHistory = await _service.GetByIdAsync(id);
            return Json(new { success = true, message = "BillPrintHistory rerieved Successfully", data = BillPrintHistory });
        }
        catch (Exception)
        {

            throw;
        }
    }
}