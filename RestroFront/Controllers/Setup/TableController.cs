using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Helpers;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;
using static RestaurantManagementSystem.Web.Common.Permissions;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class TableController : Controller
{
    private readonly ITableService _service;
    private readonly MVCDropdownHelper _helper;
    private readonly IOrderService _orderService;
    private readonly IOutletService _outletService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ISettingService _settingService;
    public TableController(
        ITableService service, MVCDropdownHelper helper, IOrderService orderService, IOutletService outletService, IHttpContextAccessor httpContextAccessor, ISettingService settingService)
    {
        _service = service;
        _helper = helper;
        _orderService = orderService;
        _outletService = outletService;
        _httpContextAccessor = httpContextAccessor;
        _settingService = settingService;
    }


    [Permission(Permissions.Tables.View)]
    public async Task<IActionResult> Index(
        int? OutletId = null,
        string? search = null)
    {
        TableandOutletResponseDto tableandOutletResponseDto = new();
        var result = await _service.GetAllAsync();
        var outlets = await _outletService.GetAllAsync();
        foreach (var item in result.Items)
        {
            var outlet = await _outletService.GetByIdAsync(item.OutletId);
            if(outlet is not null)
            {
                item.OutletName = outlet.Name;
            }
        }
        if (OutletId is not null)
        {
            result.Items = result.Items.Where(x => x.OutletId == OutletId).ToList();
        }


        ViewBag.Outlets = await _helper.GetOutletDropdownAsync(null, true);

        tableandOutletResponseDto.Tables = result.Items;
        tableandOutletResponseDto.Outlets = outlets.Items;
        return View(tableandOutletResponseDto);
    }

    [Permission(Permissions.Tables.Create)]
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

    [Permission(Permissions.Tables.Create)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TableDto model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check If Name value Already Exists
            var duplicateCheck = await _settingService.CheckDuplicateAsync(
                tableName: "Tables",
                columnName1: "Name",
                value1: model.Name,
                columnName2: "OutletId",
                value2: model.OutletId.ToString());

            if (duplicateCheck)
            {
                return Json(new { success = false, message = $"Table {model.Name} Already Exists" });
            }

            var result =
                await _service.CreateAsync(model);

            if (!result)
            {
                TempData["Error"] =
                    "Failed to create Table header.";

                return Json(new { success = false, message = $"Failed to Create Table" });
            }

            TempData["Success"] =
                "Table Header created successfully.";

            return Json(new { success = true, message = $"Table {model.Name} Header created successfully." });
        }
        catch (Exception)
        {

            throw;
        }
    }


    [Permission(Permissions.Tables.Edit)]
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



    [Permission(Permissions.Tables.Edit)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromBody]TableDto model)
    {
        if (!ModelState.IsValid)
        {
            return Json(new { success = false, message = "Table Update Failed" });
        }


        // Check If Name value Already Exists
        var duplicateCheck = await _settingService.CheckDuplicateAsync(
            tableName: "Tables",
            columnName1: "Name",
            value1: model.Name,
            columnName2: "OutletId",
            value2: model.OutletId.ToString(),
            idColumnName: "TableId",
            excludeId: model.TableId);

        if (duplicateCheck)
        {
            return Json(new { success = false, message = $"Table {model.Name} Already Exists" });
        }


        var result =
            await _service.UpdateAsync(model);

        if (!result)
        {
            TempData["Error"] = "Update failed.";
            return Json(new { success = false, message = $"Failed to Update Table" });
        }

        TempData["Success"] = "Updated successfully.";
        return Json(new { success = true, message = $"Table {model.Name} updated successfully for Table Id {model.TableId}." });
    }


    [Permission(Permissions.Tables.Delete)]

    [HttpPost]
    public async Task<IActionResult> Delete(int TableId)
    {
        try
        {

            if (TableId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid Table. Please Contact Support."
                });
            }

            //Check If Table Exists in Orders
            var tablesExistsInOrders = await _service.CheckTableExistsByTableId(TableId,SessionHelper.GetBranchId(_httpContextAccessor));
            if (tablesExistsInOrders)
            {
                return Json(new
                {
                    success = false,
                    message = "Table is currently in use in orders. Cannot delete."
                });
            }


            var result = await _service.DeleteAsync(TableId);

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

    [Route("GetUnOccupiedTables")]
    public async Task<IActionResult> GetUnOccupiedTables(bool isOccupied)
    {
        try
        {
            var tables = await _service.GetAllAsync();
            var filterTables = tables.Items.Where(x => x.IsOccupied == isOccupied);
            return Json(new { success = true, message = "Tables Retrieved SuccessFully", data = filterTables });
        }
        catch (Exception)
        {

            throw;
        }
    }

    [Route("UpdateOrderTable")]
    public async Task<IActionResult> UpdateOrderTable(int OrderId, int TableId)
    {
        try
        {
            var currentOrder = await _orderService.GetByIdAsync(OrderId);

            if (currentOrder is not null)
            {
                // Store old table before changing it
                var previousTableId = currentOrder.TableId;

                // Update order with new table
                currentOrder.TableId = TableId;
                await _orderService.UpdateAsync(currentOrder);

                // Set new table occupied
                var newTable = await _service.GetByIdAsync(TableId);
                if (newTable is not null)
                {
                    newTable.IsOccupied = true;
                    await _service.UpdateAsync(newTable);
                }

                // Free old table
                if (previousTableId > 0 && previousTableId != TableId)
                {
                    var oldTable = await _service.GetByIdAsync(previousTableId);
                    if (oldTable is not null)
                    {
                        oldTable.IsOccupied = false;
                        await _service.UpdateAsync(oldTable);
                    }
                }

                return Json(new
                {
                    success = true,
                    message = $"Order shifted to Table {TableId}"
                });
            }

            return Json(new
            {
                success = false,
                message = "Order not found."
            });
        }
        catch (Exception)
        {

            throw;
        }
    }


    [Route("GetTableById")]
    public async Task<IActionResult> GetTableById(int TableId)
    {
        try
        {
            var table = await _service.GetByIdAsync(TableId);
            if(table is not null)
            {
                var outlet = await _outletService.GetByIdAsync(table.OutletId);
                table.OutletName = outlet.Name;
            }
            return Json(new { success = true, message = "Tables Retrieved SuccessFully", data = table });
        }
        catch (Exception)
        {

            throw;
        }
    }


}