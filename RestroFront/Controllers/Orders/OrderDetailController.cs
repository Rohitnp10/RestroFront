using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.ViewModels.Orders;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class OrderDetailController : Controller
{
    private readonly IOrderDetailService _service;
    private readonly IMenuService _menuService;

    public OrderDetailController(
        IOrderDetailService service, IMenuService menuService)
    {
        _service = service;
        _menuService = menuService;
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
        OrdersDetailDto model)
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

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var data =
            await _service.GetByIdAsync(id);

        if (data == null)
        {
            return NotFound();
        }

        var vm = new OrdersDetailViewModel
        {
            OrdersDetailId = data.OrdersDetailId,
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        OrdersDetailDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result =
            await _service.UpdateAsync(model);

        if (!result)
        {
            TempData["Error"] =
                "Update failed.";

            return View(model);
        }

        TempData["Success"] =
            "Updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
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

    [Route("GetOrderDetailById")]
    public async Task<IActionResult> GetOrderDetailById(int OrderDetailId)
    {
        try
        {
            if (OrderDetailId > 0)
            {
                var orderDetail = await _service.GetByIdAsync(OrderDetailId);
                if (orderDetail is not null)
                    orderDetail.StatusName = orderDetail.Status.ToString();
                var menu = await _menuService.GetByIdAsync(orderDetail.MenuId);
                return Json(new { success = true, data = orderDetail, menuData = menu });
            }
            return Json(new { success = false, message = $"Error Occured While Retrieving OrderDetails of OrderDetailId: {OrderDetailId}" });
        }
        catch (Exception)
        {

            throw;
        }
    }
}