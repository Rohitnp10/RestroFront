using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Web.Common;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class TokenTypeController : Controller
{
    private readonly ITokenTypeService _service;
    private readonly ISettingService _settingService;

    public TokenTypeController(ITokenTypeService service, ISettingService settingService)
    {
        _service = service;
        _settingService = settingService;
    }

    [Permission(Permissions.TokenType.View)]
    public async Task<IActionResult> Index(
        int page = 1,
        string? search = null)
    {
        try
        {
            var result = await _service.GetAllAsync(page, 10, search);
            return View(result);
        }
        catch (Exception)
        {

            throw;
        }
    }


    [Permission(Permissions.TokenType.Create)]
    public IActionResult Create()
    {
        return View();
    }


    [Permission(Permissions.TokenType.Create)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TokenTypeDto model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check If Name value Already Exists
            var duplicateCheck = await _settingService.CheckDuplicateAsync(
                tableName: "TokenType",
                columnName1: "TokenTypeId",
                value1: model.Name);

            if (duplicateCheck)
            {
                return Json(new { success = false, message = $"TokenType {model.Name} Already Exists" });
            }

            var result =
                await _service.CreateAsync(model);

            if (!result)
            {
                TempData["Error"] = "Failed to create token type.";
                return Json(new { success = false, message = "Failed to create Token Type." });
            }

            TempData["Success"] = "Token Type created successfully.";
            return Json(new { success = true, message = $"Token Type {model.Name} created successfully." });

        }
        catch (Exception)
        {

            throw;
        }
    }


    [Permission(Permissions.TokenType.Edit)]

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


    [Permission(Permissions.TokenType.Edit)]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromBody]TokenTypeDto model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check If Name value Already Exists
            var duplicateCheck = await _settingService.CheckDuplicateAsync(
                tableName: "TokenType",
                columnName1: "TokenTypeId",
                value1: model.Name,
                idColumnName: "TokenTypeId",
                excludeId: model.TokenTypeId);

            if (duplicateCheck)
            {
                return Json(new { success = false, message = $"TokenType {model.Name} Already Exists" });
            }

            var result =
                await _service.UpdateAsync(model);

            if (!result)
            {
                TempData["Error"] =
                    "Update failed.";

                return Json(new { success = false, message = "Token Type Update failed" });
            }

            TempData["Success"] = "Updated successfully.";

            return Json(new { success = true, message = $"Token Type {model.Name} updated successfully for Token Type Id {model.TokenTypeId}." });
        }
        catch (Exception)
        {

            throw;
        }
    }



    [Permission(Permissions.TokenType.Delete)]
    [HttpPost]
    public async Task<IActionResult> Delete(int TokenTypeId)
    {
        try
        {
            var result =
          await _service.DeleteAsync(TokenTypeId);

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

    [Route("GetAllTokenTypes")]
    public async Task<IActionResult> GetAllTokenTypes()
    {
        try
        {
            var tokenTypes = await _service.GetAllAsync();
            return Json(new { success = true, message = "Data Retrieved Successfully", data = tokenTypes });
        }
        catch (Exception)
        {

            throw;
        }
    }

    [Route("GetTokenById")]
    public async Task<IActionResult> GetTokenById(int TokenTypeId)
    {
        try
        {
            var tokenType = await _service.GetByIdAsync(TokenTypeId);
            return Json(new { success = true, message = "Data Retrieved Successfully", data = tokenType });
        }
        catch (Exception)
        {

            throw;
        }
    }



}