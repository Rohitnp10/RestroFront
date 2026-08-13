using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Web.Common;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class MenuAddonMappingController : Controller
{
    private readonly IMenuAddonMappingService _service;
    private readonly IMenuAddonService _menuAddonService;
    private readonly IMenuAddonMappingService _menuAddonMappingService;
    private readonly MVCDropdownHelper _helper;

    public MenuAddonMappingController(
        IMenuAddonMappingService service, MVCDropdownHelper helper, IMenuAddonService menuAddonService, IMenuAddonMappingService menuAddonMappingService)
    {
        _service = service;
        _helper = helper;
        _menuAddonService = menuAddonService;
        _menuAddonMappingService = menuAddonMappingService;
    }


    [Permission(Permissions.MenuAddonMapping.View)]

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


    [Permission(Permissions.MenuAddons.Create)]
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

    [Permission(Permissions.MenuAddons.Create)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MenuAddonMappingDto model)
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
                    "Failed to create MenuAddonMapping header.";

                return Json(new { success = false, message = $"Failed to Create MenuAddonMapping" });
            }

            TempData["Success"] =
                "MenuAddonMapping Header created successfully.";

            return Json(new { success = true, message = $"MenuAddonMapping {model.MenuAddonId} Header created successfully." });
        }
        catch (Exception)
        {

            throw;
        }
    }

    [Permission(Permissions.MenuAddons.Edit)]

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


    [Permission(Permissions.MenuAddons.Edit)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(MenuAddonMappingDto model)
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
            return Json(new { success = false, message = $"Failed to Update MenuAddonMapping" });
        }

        TempData["Success"] = "Updated successfully.";
        return Json(new { success = true, message = $"MenuAddonMapping {model.MenuAddonId} updated successfully for MenuAddonMapping Id {model.MenuAddonMappingId}." });
    }



    [Permission(Permissions.MenuAddons.Delete)]

    [HttpPost]
    public async Task<IActionResult> Delete(int MenuAddonMappingId)
    {
        try
        {
            var result = await _service.DeleteAsync(MenuAddonMappingId);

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


    [Route("GetMenuMappedAddonsByMenuId")]
    [HttpGet]
    public async Task<IActionResult> GetMenuMappedAddonsByMenuId(int MenuId)
    {
        try
        {
            MenuMapandAddonDto menuMapandAddonDto = new();

            var mappedAddonByMenuId = await _service.GetAddonsByMenuIdAsync(MenuId);
            var addonList = await _menuAddonService.GetAllAsync();

            if (mappedAddonByMenuId is not null && mappedAddonByMenuId.Count > 0)
            {
                foreach (var item in mappedAddonByMenuId)
                {
                    var menuaddonMapping = await _menuAddonMappingService.GetByMenuAddonIdAsync(item.MenuAddonId);
                    if(menuaddonMapping is not null)
                    {
                        item.MenuAddonMappingId = menuaddonMapping.MenuAddonMappingId;
                    }
                }
                menuMapandAddonDto.mappedAddonMenus = mappedAddonByMenuId;
            }

            if (addonList is not null && addonList.Items.Count > 0)
            {
                menuMapandAddonDto.menuAddonDtos = addonList.Items;
            }

            return Json(new { success = true, message = "Data Retrieved Successfully", data = menuMapandAddonDto });
        }
        catch (Exception)
        {

            throw;
        }
    }



    //[Route("CreateUpdateBulkMenuAddon")]
    //[HttpPost]
    //public async Task<IActionResult> CreateUpdateBulkMenuAddon([FromBody] MenuAddonMappingRequestDto model)
    //{
    //    try
    //    {
    //        var filterNewMenuAddonMapping = model.MenuAddonMappings.Where(x=>x.MenuAddonMappingId == 0);
    //        var filterCurrentMenuAddonMapping = model.MenuAddonMappings.Where(x=>x.MenuAddonMappingId > 0);

    //        var createBulkMenuAddon = await _service.CreateBulkAsync(filterNewMenuAddonMapping);

    //        var updateBulkMenuAddon = await _service.UpdateBulkAsync(filterCurrentMenuAddonMapping);

    //        if (createBulkMenuAddon <= 0 && updateBulkMenuAddon <= 0)
    //        {
    //            return Json(new { success = false, message = $"Failed to Create or Update MenuAddonMapping" });
    //        }

    //        return Json(new { success = true, message = $"MenuAddonMapping created successfully." });
    //    }
    //    catch (Exception)
    //    {
    //        throw;
    //    }
    //}



    [Route("CreateBulkMenuAddon")]
    [HttpPost]
    public async Task<IActionResult> CreateBulkMenuAddon([FromBody] List<MenuAddonMappingDto> model)
    {
        try
        {
            var createBulkMenuAddon = await _service.CreateBulkAsync(model);
            if (createBulkMenuAddon <= 0)
            {
                return Json(new { success = false, message = $"Failed to Create MenuAddonMapping" });
            }

            return Json(new { success = true, message = $"MenuAddonMapping created successfully." });
        }
        catch (Exception)
        {
            throw;
        }
    }


    [Route("UpdateBulkMenuAddon")]
    [HttpPost]
    public async Task<IActionResult> UpdateBulkMenuAddon([FromBody] List<MenuAddonMappingDto> model)
    {
        try
        {
            var updateBulkMenuAddon = await _service.UpdateBulkAsync(model);
            if (updateBulkMenuAddon <= 0)
            {
                return Json(new { success = false, message = $"Failed to Update MenuAddonMapping" });
            }

            return Json(new { success = true, message = $"MenuAddonMapping updated successfully." });
        }
        catch (Exception)
        {
            throw;
        }
    }

    [Route("CreateUpdateBulkMenuAddon")]
    [HttpPost]
    public async Task<IActionResult> CreateUpdateBulkMenuAddon(
    [FromBody] MenuAddonMappingRequestDto model)
    {
        try
        {
            var newMappings =
                model.MenuAddonMappings
                .Where(x => x.MenuAddonMappingId == 0)
                .ToList();


            var updateMappings =
                model.MenuAddonMappings
                .Where(x => x.MenuAddonMappingId > 0)
                .ToList();



            int createCount = 0;
            int updateCount = 0;
            int deleteCount = 0;



            // create new addon mappings
            if (newMappings.Any())
            {
                createCount =
                    await _service.CreateBulkAsync(newMappings);
            }



            // update existing addon mappings
            if (updateMappings.Any())
            {
                updateCount =
                    await _service.UpdateBulkAsync(updateMappings);
            }



            // selected existing mappings
            var selectedMappingIds =
                model.MenuAddonMappings
                .Where(x => x.MenuAddonMappingId > 0)
                .Select(x => x.MenuAddonMappingId)
                .ToList();



            // unchecked old mappings
            var deletedMappings =
                model.CurrentMenuAddonMappingIds
                .Except(selectedMappingIds)
                .Select(id => new MenuAddonMappingDto
                {
                    MenuAddonMappingId = id
                })
                .ToList();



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
                message = "Menu Addon Mapping saved successfully"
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









}