using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Helpers;
using RestaurantManagementSystem.Web.Services.Implementations;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;
using static RestaurantManagementSystem.Web.Common.Permissions;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class MenuController : Controller
{
    private readonly IMenuService _service;
    private readonly IMenuHeaderService _menuHeader;
    private readonly MVCDropdownHelper _helper;
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly IMenuVariationService _menuVariationService;
    private readonly IMenuAddonService _menuAddonService;
    private readonly IWebHostEnvironment _environment;
    private readonly ISettingService _settingService;
    private readonly IMenuAddonMappingService _menuAddonMappingService;
    public MenuController(
        IMenuService service, IMenuHeaderService menuHeader, MVCDropdownHelper helper, IHttpContextAccessor contextAccessor, IMenuVariationService menuVariationService, IMenuAddonService menuAddonService, IWebHostEnvironment environment, ISettingService settingService, IMenuAddonMappingService menuAddonMappingService)
    {
        _service = service;
        _menuHeader = menuHeader;
        _helper = helper;
        _contextAccessor = contextAccessor;
        _menuVariationService = menuVariationService;
        _menuAddonService = menuAddonService;
        _environment = environment;
        _settingService = settingService;
        _menuAddonMappingService = menuAddonMappingService;
    }

    [Permission(Permissions.Menu.View)]
    public async Task<IActionResult> Index(
        int page = 1,
        string? search = null)
    {
        try
        {
            MenuHeaderViewModel menuHeaderViewModel = new();
            MenuAddonDto menuAddonDto = new();
            var result = await _service.GetAllMenuHierarchyAsync(page, 10, search);
            result.MenuHeaderViewModel = menuHeaderViewModel;
            result.MenuAddonDto = menuAddonDto;
            return View(result);
        }
        catch (Exception)
        {

            throw;
        }
    }

    [Permission(Permissions.Menu.Create)]

    public async Task<IActionResult> Create()
    {
        try
        {
            ViewBag.Menuheaders = await _helper.GetMenuHeaderDropdownAsync();
            ViewBag.TokenTypes = await _helper.GetTokenTypeDropdownAsync();
            return View();

        }
        catch (Exception)
        {

            throw;
        }
    }


    [Permission(Permissions.Menu.Create)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
    string menuJson,
    IFormFile attachment)
    {
        try
        {
            // Check If Name value Already Exists
            var duplicateCheck = await _settingService.CheckDuplicateAsync(
           tableName: "Menu",
           columnName1: "Name",
           value1: JsonConvert.DeserializeObject<MenuDto>(menuJson).Name
       );

            if (duplicateCheck)
            {
                return Json(new
                {
                    success = false,
                    message = $"Menu {JsonConvert.DeserializeObject<MenuDto>(menuJson).Name} Already Exists"
                });
            }

            var model = JsonConvert.DeserializeObject<MenuDto>(menuJson);

            if (model == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid menu data."
                });
            }

            // Save file
            if (attachment != null && attachment.Length > 0)
            {
                var extension = Path.GetExtension(attachment.FileName);

                if (string.IsNullOrEmpty(extension))
                {
                    extension = ".jpg"; // fallback
                }

                var fileName = Guid.NewGuid() + extension;

                var folder = Path.Combine(_environment.WebRootPath, "uploads", "menu");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                var filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await attachment.CopyToAsync(stream);
                }

                model.ImagePath = "/uploads/menu/" + fileName;
            }

            model.BranchId =
                SessionHelper.GetBranchId(_contextAccessor);

            model.CreatedBy =
                User.Identity?.Name;

            var menu =
                await _service.CreateAsync(model);

            if (menu > 0 &&
                model.MenuVariations != null)
            {
                foreach (var item in model.MenuVariations)
                {
                    item.MenuId = menu;
                }

                await _menuVariationService
                    .CreateBulkAsync(model.MenuVariations);
            }

            return Json(new
            {
                success = true,
                message = "Menu created successfully"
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


    [Permission(Permissions.Menu.Edit)]

    public async Task<IActionResult> Edit(int id)
    {
        MenuDto menu = new();
        menu = await _service.GetByIdAsync(id);
        ViewBag.Menuheaders = await _helper.GetMenuHeaderDropdownAsync();
        ViewBag.TokenTypes = await _helper.GetTokenTypeDropdownAsync();
        if (menu == null)
        {
            return NotFound();
        }

        return View(menu);
    }


    [Permission(Permissions.Menu.Edit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
    string menuJson,
    IFormFile attachment)
    {
        try
        {
            var model =
                JsonConvert.DeserializeObject<MenuDto>(menuJson);

            // Check if another Menu already has the same Name
            var duplicateCheck = await _settingService.CheckDuplicateAsync(
                tableName: "Menu",
                columnName1: "Name",
                value1: model.Name,
                idColumnName: "MenuId",
                excludeId: model.MenuId
            );

            if (duplicateCheck)
            {
                return Json(new
                {
                    success = false,
                    message = $"Menu {JsonConvert.DeserializeObject<MenuDto>(menuJson).Name} already exists."
                });
            }

            if (model == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid menu data."
                });
            }

            // Upload new image if selected
            if (attachment != null && attachment.Length > 0)
            {
                var extension =
                    Path.GetExtension(attachment.FileName);

                if (string.IsNullOrEmpty(extension))
                {
                    extension = ".jpg";
                }

                var fileName =
                    $"{Guid.NewGuid()}{extension}";

                var folder =
                    Path.Combine(
                        _environment.WebRootPath,
                        "uploads",
                        "menu");

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                var filePath =
                    Path.Combine(folder, fileName);

                using (var stream =
                       new FileStream(filePath, FileMode.Create))
                {
                    await attachment.CopyToAsync(stream);
                }

                model.ImagePath =
                    $"/uploads/menu/{fileName}";
            }

            model.ModifiedDate = DateTime.Now;
            model.ModifiedBy =
                SessionHelper.GetFullName(_contextAccessor);
            //Check if Attachment Is Sent as NUll and Assign previous FileName if Exists
            if (string.IsNullOrEmpty(model.ImagePath))
            {
                var menu = await _service.GetByIdAsync(model.MenuId);
                if (menu is not null)
                {
                    if (!string.IsNullOrEmpty(menu.ImagePath))
                    {
                        model.ImagePath = menu.ImagePath;
                    }
                }
            }
            //Update Menu
            var result =
                await _service.UpdateAsync(model);
            if (result)
            {

                if (model.MenuVariations != null &&
                    model.MenuVariations.Count > 0)
                {
                    var updateVariationList =
                        model.MenuVariations
                        .Where(x => x.MenuVariationId != 0)
                        .ToList();

                    if (updateVariationList.Any())
                    {
                        await _menuVariationService
                            .UpdateBulkAsync(updateVariationList);
                    }

                    var createVariationList =
                        model.MenuVariations
                        .Where(x => x.MenuVariationId == 0)
                        .ToList();

                    if (createVariationList.Any())
                    {
                        foreach (var item in createVariationList)
                        {
                            item.MenuId = model.MenuId;
                        }

                        await _menuVariationService
                            .CreateBulkAsync(createVariationList);
                    }
                }

                return Json(new
                {
                    success = true,
                    message = $"Menu updated successfully of menu: {model.Name}"
                });
            }
            return Json(new { success = false, message = "Failed to Update Menu" });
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


    [Permission(Permissions.Menu.Delete)]
    [HttpPost]
    public async Task<IActionResult> Delete(int MenuId)
    {
        try
        {
            if (MenuId == 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Issue in Finding Menu. Please Contact System Administrator"
                });
            }

            //Check If MenuHeader Exists in Menu
            var menuExistsCheck = await _service.CheckMenuExistsByMenuId(MenuId, SessionHelper.GetBranchId(_contextAccessor));
            if (menuExistsCheck)
            {
                return Json(new { success = false, message = "Cannot Delete MenuHeader. Menu Exists Under this MenuHeader" });

            }


            var result = await _service.DeleteAsync(MenuId);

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


    //[Route("GetAllMenusandItems")]
    //public async Task<IActionResult> GetAllMenusandItems(string SearchText)
    //{
    //    try
    //    {
    //        if (!string.IsNullOrEmpty(SearchText))
    //        {

    //            var menuLists = await _service.GetAllAsync();
    //            var filterMenus = menuLists.Items.Where(x => (!string.IsNullOrEmpty(x.Name) && x.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
    //                              || (!string.IsNullOrEmpty(x.Description) && x.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
    //                              || x.Price.ToString().Contains(SearchText)).ToList();

    //            var menuvariationLists = await _menuVariationService.GetAllAsync();

    //            var menuAddons = await _menuAddonService.GetAllAsync();

    //            var menuAddonsMappin = await _menuAddonMappingService.GetAllAsync();

    //            var menuIds = filterMenus.Select(x => x.MenuId).ToList();

    //            var filtermenuVariations = menuvariationLists.Items
    //                .Where(x => menuIds.Contains(x.MenuId.Value))
    //                .ToList();

    //            var filtermenuAddons = menuAddons.Items
    //               .Where(x => menuIds.Contains(x.MenuId.Value))
    //               .ToList();

    //            return Json(new { success = true, data = new { filterMenus, filtermenuVariations } });
    //        }
    //        return Json(new { success = false, message = "No Data Found", data = " " });

    //    }
    //    catch (Exception)
    //    {
    //        throw;
    //    }
    //}

    [Route("GetAllMenusandItems")]
    public async Task<IActionResult> GetAllMenusandItems(string SearchText)
    {
        try
        {
            if (string.IsNullOrEmpty(SearchText))
                return Json(new { success = false, message = "No Data Found", data = " " });

            var menuLists = await _service.GetAllAsync();
            var filterMenus = menuLists.Items.Where(x =>
                    (!string.IsNullOrEmpty(x.Name) && x.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
                 || (!string.IsNullOrEmpty(x.Description) && x.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
                 || x.Price.ToString().Contains(SearchText))
                .ToList();

            var menuIds = filterMenus.Select(x => x.MenuId).ToList();

            // Variations DO carry MenuId directly — this part was already correct.
            var menuvariationLists = await _menuVariationService.GetAllAsync();
            var filtermenuVariations = menuvariationLists.Items
                .Where(x => x.MenuId.HasValue && menuIds.Contains(x.MenuId.Value))
                .ToList();

            // FIX: Addons must go through MenuAddonMapping — MenuAddons has no MenuId column.
            var menuAddonMappings = await _menuAddonMappingService.GetAllAsync();
            var relevantMappings = menuAddonMappings.Items
                .Where(x => menuIds.Contains(x.MenuId))
                .ToList();

            var menuAddons = await _menuAddonService.GetAllAsync();

            // FIX: project addons WITH the owning MenuId (pulled from the mapping row),
            // so the client-side filter (x => x.menuId === menu.menuId) has something to match on —
            // same shape filtermenuVariations already has.
            var filtermenuAddons = relevantMappings
                .Join(menuAddons.Items,
                      mapping => mapping.MenuAddonId,
                      addon => addon.MenuAddonId,
                      (mapping, addon) => new
                      {
                          menuId = mapping.MenuId,
                          menuAddonId = addon.MenuAddonId,
                          name = addon.Name,
                          price = addon.Price
                      })
                .ToList();

            return Json(new { success = true, data = new { filterMenus, filtermenuVariations, filtermenuAddons } });
        }
        catch (Exception)
        {
            throw;
        }
    }


    //[Route("GetAllMenusandItems")]
    //public async Task<IActionResult> GetAllMenusandItems(string? SearchText, int? MenuHeaderId)
    //{
    //    try
    //    {
    //        // No longer requires SearchText — browsing by header alone is now valid.
    //        if (string.IsNullOrWhiteSpace(SearchText) && !MenuHeaderId.HasValue)
    //        {
    //            return Json(new { success = false, message = "No Data Found", data = " " });
    //        }


    //        var result = await _service.SearchMenusAsync(SearchText, SessionHelper.GetBranchId(_contextAccessor), MenuHeaderId);

    //        return Json(new
    //        {
    //            success = true,
    //            data = new
    //            {
    //                filterMenus = result.FilterMenus,
    //                filtermenuVariations = result.FilterMenuVariations,
    //                filtermenuAddons = result.FilterMenuAddons,
    //                filtermenuToppings = result.FilterMenuToppings
    //            }
    //        });
    //    }
    //    catch (Exception)
    //    {
    //        throw;
    //    }
    //}

    [Route("GetMenuById")]
    public async Task<IActionResult> getMenuById(int MenuId)
    {
        try
        {
            var menu = await _service.GetByIdAsync(MenuId);
            return Json(new { success = true, message = "MenuId rerieved Successfully", data = menu });
        }
        catch (Exception)
        {

            throw;
        }
    }


}