using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Web.Common;
using RestroFront.Helpers;
using RestroFront.Interfaces.YearClose;

[Authorize]

public class MenuImportController : Controller
{

    private readonly IMenuImportService _service;
    private readonly IFiscalYearService _yearService;


    public MenuImportController(
    IMenuImportService service, IFiscalYearService yearService)
    {
        _service = service;
        _yearService = yearService;
    }


    [Permission(Permissions.MenuImport.View)]
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }




    //[HttpPost]
    //public async Task<IActionResult> Import(
    //IFormFile file)
    //{


    //    try
    //    {
    //        if (file == null)
    //        {
    //            TempData["error"] = "Select file";
    //            return RedirectToAction("Index");
    //        }



    //        var result =
    //        await _service.ImportExcelAsync(file);



    //        if (result.Success)
    //        {
    //            TempData["success"] =
    //            $"Imported {result.Data.MenusImported} menus";
    //        }
    //        else
    //        {
    //            TempData["error"] =
    //            "Import failed";
    //        }



    //        return RedirectToAction("Index");
    //    }
    //    catch (Exception)
    //    {

    //        throw;
    //    }

    //}

    [Permission(Permissions.MenuImport.Create)]
    [HttpPost]
    public async Task<IActionResult> Import(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return Json(new { success = false, message = "Please select a file" });
        }

        try
        {
            var result = await _service.ImportExcelAsync(file);

            if (result.Success)
            {
                return Json(new
                {
                    success = true,
                    message = $"Imported {result.Data.MenusImported} menus"
                });
            }

            return Json(new { success = false, message = result.Message ?? "Import failed" });
        }
        catch (Exception)
        {
            return Json(new { success = false, message = "An error occurred while importing the file" });
        }
    }

    [Permission(Permissions.IrdAliaImport.Create)]
    [HttpPost]
    public async Task<IActionResult> IrdAliaImport(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return Json(new { success = false, message = "Please select a file." });
        }

        var result = await _yearService.ImportMaterializedViewMigrationDataAsync(file);

        if (result == null)
        {
            return Json(new { success = false, message = "Import failed." });
        }

        return Json(new
        {
            success = result.SuccessCount > 0,
            message = $"Imported {result.SuccessCount}/{result.TotalRows} rows. Skipped {result.SkippedRows}.",
            errors = result.Errors
        });
    }

}