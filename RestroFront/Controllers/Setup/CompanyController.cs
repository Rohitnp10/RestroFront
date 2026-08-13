using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class CompanyController : Controller
{
    private readonly ICompanyService _service;

    public CompanyController(
        ICompanyService service)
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

        var firstItem = result.Items?.FirstOrDefault();

        if (firstItem != null)
        {
            var companyId = firstItem.CompanyId; // breakpoint here

            return RedirectToAction(
                nameof(Edit),
                new { id = companyId });
        }


        return View(result);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CompanyViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            //var result =
            //    await _service.CreateAsync(model);

            //if (!result)
            //{
            //    TempData["Error"] ="Failed to create Company.";
            //    return Json(new{success = false, message="" });
            //}

            //TempData["Success"] =
            //    "Menu Header created successfully.";

            return Json(new { success = false, message="Please Contact System Provider."});
        }
        catch (Exception)
        {

            throw;
        }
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
            return View("Edit",data);
        }
        catch (Exception)
        {

            throw;
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        CompanyViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _service.UpdateAsync(model);

            if (!result)
            {
                TempData["Error"] = "Update failed.";
                return Json(new { success = false, message = "Company Detail Update Failed" });
            }

            TempData["Success"] = "Updated successfully.";
            return Json(new { success = true, message= "Company Detail Updated Successfully"});
        }
        catch (Exception)
        {

            throw;
        }
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var result =
          await _service.DeleteAsync(id);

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


}