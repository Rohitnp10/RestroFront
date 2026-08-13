using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class NumberSequenceController : Controller
{
    private readonly INumberSequenceService _service;

    public NumberSequenceController(
        INumberSequenceService service)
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
        NumberSequenceDto model)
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

        return Json(new { success = true, message = $"NumberSequence {model.CurrentNumber} Created Successfully" });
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
    public async Task<IActionResult> Edit(
        NumberSequenceDto model)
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

        return Json(new { success = true, message = $"NumberSequence {model.CurrentNumber} Updated Successfully of Id:{model.NumberSequenceId}" });

    }

    [HttpPost]
    public async Task<IActionResult> Delete(int NumberSequenceId)
    {
        try
        {
            if (NumberSequenceId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid NumberSequence. Please Contact Support."
                });
            }
            var result = await _service.DeleteAsync(NumberSequenceId);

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


    public async Task<IActionResult> getNumberSequenceById(int id)
    {
        try
        {
            var NumberSequence = await _service.GetByIdAsync(id);
            return Json(new { success = true, message = "NumberSequence rerieved Successfully", data = NumberSequence });
        }
        catch (Exception)
        {

            throw;
        }
    }
}