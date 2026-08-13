using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Web.Services.Implementations;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class MenuToppingMappingController : Controller
{
    private readonly IMenuToppingMappingService _service;
    private readonly IMenuToppingService _menuToppingService;
    private readonly IMenuToppingMappingService _menuToppingMappingService;
    private readonly MVCDropdownHelper _helper;
    private readonly ILogger<MenuToppingMappingController> _logger;

    public MenuToppingMappingController(
        IMenuToppingMappingService service, MVCDropdownHelper helper, IMenuToppingService menuToppingService, IMenuToppingMappingService menuToppingMappingService, ILogger<MenuToppingMappingController> logger)
    {
        _service = service;
        _helper = helper;
        _menuToppingService = menuToppingService;
        _menuToppingMappingService = menuToppingMappingService;
        _logger = logger;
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MenuToppingMappingDto model)
    {
        try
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
                    "Failed to create MenuToppingMapping header.";

                return Json(new { success = false, message = $"Failed to Create MenuToppingMapping" });
            }

            TempData["Success"] =
                "MenuToppingMapping Header created successfully.";

            return Json(new { success = true, message = $"MenuToppingMapping {model.MenuToppingId} Header created successfully." });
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(MenuToppingMappingDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result =
            await _service.UpdateAsync(model);

        if (!result)
        {
            TempData["Error"] = "Update failed.";
            return Json(new { success = false, message = $"Failed to Update MenuToppingMapping" });
        }

        TempData["Success"] = "Updated successfully.";
        return Json(new { success = true, message = $"MenuToppingMapping {model.MenuToppingId} updated successfully for MenuToppingMapping Id {model.MenuToppingMappingId}." });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int MenuToppingMappingId)
    {
        try
        {
            var result = await _service.DeleteAsync(MenuToppingMappingId);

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


    [Route("GetMenuMappedToppingsByMenuandVariationId")]
    [HttpGet]
    public async Task<IActionResult> GetMenuMappedToppingsByMenuandVariationId(int MenuId, int VariationId)
    {
        try
        {
            MenuMapandToppingDto menuMapandToppingDto = new();

            var mappedToppingByMenuId = await _service.GetToppingsByMenuandVariationIdAsync(MenuId, VariationId);
            var ToppingList = await _menuToppingService.GetAllAsync();

            if (mappedToppingByMenuId is not null && mappedToppingByMenuId.Count > 0)
            {
                foreach (var item in mappedToppingByMenuId)
                {
                    var menuToppingMapping = await _menuToppingMappingService.GetByMenuToppingIdAsync(item.MenuToppingId);
                    if (menuToppingMapping is not null)
                    {
                        item.MenuToppingMappingId = menuToppingMapping.MenuToppingMappingId;
                    }
                }
                menuMapandToppingDto.mappedToppingMenus = mappedToppingByMenuId;
            }

            if (ToppingList is not null && ToppingList.Items.Count > 0)
            {
                menuMapandToppingDto.menuToppingDtos = ToppingList.Items;
            }

            return Json(new { success = true, message = "Data Retrieved Successfully", data = menuMapandToppingDto });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetMenuMappedToppingsByMenuandVariationId for MenuId={MenuId}, VariationId={VariationId}", MenuId, VariationId);
            throw;
        }
    }



    //[Route("CreateUpdateBulkMenuTopping")]
    //[HttpPost]
    //public async Task<IActionResult> CreateUpdateBulkMenuTopping([FromBody] MenuToppingMappingRequestDto model)
    //{
    //    try
    //    {
    //        var filterNewMenuToppingMapping = model.MenuToppingMappings.Where(x => x.MenuToppingMappingId == 0);
    //        var filterCurrentMenuToppingMapping = model.MenuToppingMappings.Where(x => x.MenuToppingMappingId > 0);

    //        var createBulkMenuTopping = await _service.CreateBulkAsync(filterNewMenuToppingMapping);

    //        var updateBulkMenuTopping = await _service.UpdateBulkAsync(filterCurrentMenuToppingMapping);

    //        //Filter For Topping that are unselected / Removed By User
    //        var selectedMappingIds = model.MenuToppingMappings.Where(x => x.MenuToppingMappingId > 0)
    //                                .Select(x => x.MenuToppingMappingId).ToList();

    //        var deletedMappingIds = model.CurrentMenuToppingMappingIds
    //                               .Except(selectedMappingIds)
    //                               .ToList();

    //        if (createBulkMenuTopping <= 0 && updateBulkMenuTopping <= 0)
    //        {
    //            return Json(new { success = false, message = $"Failed to Create or Update MenuToppingMapping" });
    //        }

    //        return Json(new { success = true, message = $"MenuToppingMapping created successfully." });
    //    }
    //    catch (Exception)
    //    {
    //        throw;
    //    }
    //}

    [Route("CreateUpdateBulkMenuTopping")]
    [HttpPost]
    public async Task<IActionResult> CreateUpdateBulkMenuTopping(
    [FromBody] MenuToppingMappingRequestDto model)
    {
        try
        {
            // New mappings (checkbox selected but not saved before)
            var newMappings =
                model.MenuToppingMappings
                .Where(x => x.MenuToppingMappingId == 0)
                .ToList();


            // Existing mappings (already saved and still selected)
            var updateMappings =
                model.MenuToppingMappings
                .Where(x => x.MenuToppingMappingId > 0)
                .ToList();



            int createCount = 0;
            int updateCount = 0;
            int deleteCount = 0;



            // Insert new topping mappings
            if (newMappings.Any())
            {
                createCount =
                    await _service.CreateBulkAsync(newMappings);
            }



            // Update existing topping mappings
            if (updateMappings.Any())
            {
                updateCount =
                    await _service.UpdateBulkAsync(updateMappings);
            }



            // Existing mappings selected from UI
            var selectedMappingIds =
                model.MenuToppingMappings
                .Where(x => x.MenuToppingMappingId > 0)
                .Select(x => x.MenuToppingMappingId)
                .ToList();



            // Existing mappings from database/UI before change
            // Find unchecked ones
            var deletedMappings =
                model.CurrentMenuToppingMappingIds
                .Except(selectedMappingIds)
                .Select(id => new MenuToppingMappingDto
                {
                    MenuToppingMappingId = id
                })
                .ToList();



            // Delete unchecked mappings
            if (deletedMappings.Any())
            {
                deleteCount =
                    await _service.DeleteBulkAsync(deletedMappings);
            }



            if (createCount <= 0 &&
                updateCount <= 0 &&
                deleteCount <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "No changes found"
                });
            }



            return Json(new
            {
                success = true,
                message = "Menu Topping Mapping saved successfully"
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


    [Route("CreateBulkMenuTopping")]
    [HttpPost]
    public async Task<IActionResult> CreateBulkMenuTopping([FromBody] List<MenuToppingMappingDto> model)
    {
        try
        {
            var createBulkMenuTopping = await _service.CreateBulkAsync(model);
            if (createBulkMenuTopping <= 0)
            {
                return Json(new { success = false, message = $"Failed to Create MenuToppingMapping" });
            }

            return Json(new { success = true, message = $"MenuToppingMapping created successfully." });
        }
        catch (Exception)
        {
            throw;
        }
    }


    [Route("UpdateBulkMenuTopping")]
    [HttpPost]
    public async Task<IActionResult> UpdateBulkMenuTopping([FromBody] List<MenuToppingMappingDto> model)
    {
        try
        {
            var updateBulkMenuTopping = await _service.UpdateBulkAsync(model);
            if (updateBulkMenuTopping <= 0)
            {
                return Json(new { success = false, message = $"Failed to Update MenuToppingMapping" });
            }

            return Json(new { success = true, message = $"MenuToppingMapping updated successfully." });
        }
        catch (Exception)
        {
            throw;
        }
    }









}