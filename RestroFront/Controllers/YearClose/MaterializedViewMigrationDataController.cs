using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Web.Common;
using RestroFront.Helpers;
using RestroFront.Interfaces.YearClose;
using RestroFront.Services;

namespace RestroFront.Controllers;

public class MaterializedViewMigrationDataController : Controller
{
    private readonly IFiscalYearService _fiscalYearService;

    public MaterializedViewMigrationDataController(IFiscalYearService fiscalYearService)
    {
        _fiscalYearService = fiscalYearService;
    }

    [Permission(Permissions.IrdAliaImport.View)]
    public async Task<IActionResult> Index()
    {
        var data = await _fiscalYearService.GetAllMaterializedViewMigrationDataAsync();
        return View(data);
    }


    [Permission(Permissions.IrdAliaImport.Create)]
    [HttpPost]
    public async Task<IActionResult> Import(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return Json(new { success = false, message = "Please select a file." });
        }

        var result = await _fiscalYearService.ImportMaterializedViewMigrationDataAsync(file);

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