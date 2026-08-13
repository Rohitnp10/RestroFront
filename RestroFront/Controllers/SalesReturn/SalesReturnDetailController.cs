using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestaurantManagementSystem.Domain.Entities.SalesReturn;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class SalesReturnDetailController : Controller
{
    private readonly ISalesReturnDetailService _service;

    public SalesReturnDetailController(
        ISalesReturnDetailService service)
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
        SalesReturnDetailDto model)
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

        return Json(new { success = true, message = $"SalesReturnDetail {model.SalesReturnDetailId} Created Successfully" });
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
            var SalesReturnDetail =
                JsonConvert.DeserializeObject<SalesReturnDetailDto>(model);

            if (SalesReturnDetail == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid data."
                });
            }

            SalesReturnDetail.ModifiedBy =  User.Identity?.Name;

            SalesReturnDetail.ModifiedDate =  DateTime.Now;

            var result =
                await _service.UpdateAsync(SalesReturnDetail);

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
    public async Task<IActionResult> Delete(int SalesReturnDetailId)
    {
        try
        {
            if (SalesReturnDetailId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid SalesReturnDetail. Please Contact Support."
                });
            }
            var result = await _service.DeleteAsync(SalesReturnDetailId);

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


    public async Task<IActionResult> getSalesReturnDetailById(int id)
    {
        try
        {
            var SalesReturnDetail = await _service.GetByIdAsync(id);
            return Json(new { success = true, message = "SalesReturnDetail rerieved Successfully", data = SalesReturnDetail });
        }
        catch (Exception)
        {

            throw;
        }
    }
}