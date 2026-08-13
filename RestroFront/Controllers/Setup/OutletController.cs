using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Helpers;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class OutletController : Controller
{
    private readonly IOutletService _service;
    private readonly ITableService _tableService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ISettingService _settingService;

    public OutletController(
        IOutletService service, ITableService tableService, IHttpContextAccessor httpContextAccessor, ISettingService settingService)
    {
        _service = service;
        _tableService = tableService;
        _httpContextAccessor = httpContextAccessor;
        _settingService = settingService;
    }


    [Permission(Permissions.Outlet.View)]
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


    [Permission(Permissions.Outlet.Create)]
    public IActionResult Create()
    {
        return View();
    }


    [Permission(Permissions.Outlet.Create)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OutletDto model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check If Name value Already Exists
            var duplicateCheck = await _settingService.CheckDuplicateAsync(
                tableName: "Outlet",
                columnName1: "Name",
                value1: model.Name);

            if (duplicateCheck)
            {
                return Json(new { success = false, message = $"Outlet {model.Name} Already Exists" });
            }

            var result =
                await _service.CreateAsync(model);

            if (!result)
            {
                TempData["Error"] =
                    "Failed to create Outlet.";

                return Json(new { success = false, message = $"Error Occured while Creating Outlet." });
            }

            TempData["Success"] =
                "Outlet created successfully.";
            return Json(new { success = true, message = $"Outlet {model.Name} created successfully." });
        }
        catch (Exception)
        {

            throw;
        }
    }

    [Permission(Permissions.Outlet.Edit)]

    public async Task<IActionResult> Edit(int id)
    {
        try
        {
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
    [Permission(Permissions.Outlet.Edit)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromBody] OutletDto model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = "Outlet Update Failed"
                });
            }


            // Check If Name value Already Exists
            var duplicateCheck = await _settingService.CheckDuplicateAsync(
                tableName: "Outlet",
                columnName1: "Name",
                value1: model.Name,
                idColumnName: "OutletId",
                excludeId: model.OutletId);

            if (duplicateCheck)
            {
                return Json(new { success = false, message = $"Outlet {model.Name} Already Exists" });
            }

            var result =
                await _service.UpdateAsync(model);

            if (!result)
            {
                TempData["Error"] =
                    "Update failed.";

                return Json(new { success = false, message = $"Error Occured while Updating Outlet {model.Name}." });
            }

            TempData["Success"] =
                "Updated successfully.";

            return Json(new { success = true, message = $"Outlet {model.Name} updated successfully for OutletId={model.OutletId}." });
        }
        catch (Exception)
        {

            throw;
        }

    }


    [Permission(Permissions.Outlet.Delete)]

    [HttpPost]
    public async Task<IActionResult> Delete(int Outletid)
    {
        try
        {

            if (Outletid <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid Table. Please Contact Support."
                });
            }

            //Get Alll tables linked to Outlet
            var OutletTables = await _tableService.GetAllTablesByOutletId(Outletid, SessionHelper.GetBranchId(_httpContextAccessor));
            if(OutletTables.Count() > 0)
            {
                foreach (var item in OutletTables)
                {
                    var table = await _tableService.GetByIdAsync(item.TableId);
                    //Check If Table Exists in Orders
                  if(table is not null)
                    {
                        var tablesExistsInOrders = await _tableService.CheckTableExistsByTableId(table.TableId, SessionHelper.GetBranchId(_httpContextAccessor));
                        if (tablesExistsInOrders)
                        {
                            return Json(new
                            {
                                success = false,
                                message = "This Outlet Table is currently in use in orders. Cannot delete."
                            });
                        }
                    }
                }
            }

      

            var result = await _service.DeleteAsync(Outletid);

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


    [Route("GetOutletById")]
    public async Task<IActionResult> GetOutletById(int OutletId)
    {
        try
        {
            var outlet = await _service.GetByIdAsync(OutletId);
            return Json(new { success = true, data = outlet });
        }
        catch (Exception)
        {

            throw;
        }
    }
}