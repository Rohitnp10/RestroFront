using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Helpers;
using RestaurantManagementSystem.Web.Services.Implementations;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Orders;
using RestroFront.Models.Enums;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class OrderReturnController : Controller
{
    private readonly IOrderReturnService _service;
    private readonly IOrderService _orderService;
    private readonly IOrderDetailService _orderDetailService;
    private readonly IHttpContextAccessor _contextAccessor;


    public OrderReturnController(
        IOrderReturnService service, IOrderService orderService, IOrderDetailService orderDetailService, IHttpContextAccessor contextAccessor)
    {
        _service = service;
        _orderService = orderService;
        _orderDetailService = orderDetailService;
        _contextAccessor = contextAccessor;
    }

    [Permission(Permissions.OrderReturn.View)]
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

    [Permission(Permissions.OrderReturn.Create)]
    public IActionResult Create()
    {
        return View();
    }

    [Permission(Permissions.OrderReturn.Create)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        OrderReturnDto model)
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

        return Json(new { success = true, message = $"OrderReturn {model.Reason} Created Successfully" });
    }

    [Permission(Permissions.OrderReturn.Edit)]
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

    [Permission(Permissions.OrderReturn.Edit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        OrderReturnDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _service.UpdateAsync(model);

        if (!result)
        {
            TempData["Error"] =
                "Update failed.";

            return View(model);
        }

        TempData["Success"] =
            "Updated successfully.";

        return Json(new { success = true, message = $"OrderReturn {model.Reason} Updated Successfully of Id:{model.OrderReturnId}" });

    }


    [Permission(Permissions.OrderReturn.Delete)]
    [HttpPost]
    public async Task<IActionResult> Delete(int OrderReturnId)
    {
        try
        {
            if (OrderReturnId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid OrderReturn. Please Contact Support."
                });
            }
            var result = await _service.DeleteAsync(OrderReturnId);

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


    public async Task<IActionResult> getOrderReturnById(int id)
    {
        try
        {
            var OrderReturn = await _service.GetByIdAsync(id);
            return Json(new { success = true, message = "OrderReturn rerieved Successfully", data = OrderReturn });
        }
        catch (Exception)
        {

            throw;
        }
    }


    [HttpPost]
    [Route("OrderReturn")]
    public async Task<IActionResult> OrderReturn(int OrderDetailId, int ReturnQuantity,string Reason)
    {
        try
        {
            if (string.IsNullOrEmpty(Reason))
            {
                return Json(new
                {
                    success = false,
                    message = "Please Select Reason"
                });
            }
            if (OrderDetailId > 0)
            {
                var orderDetail = await _orderDetailService.GetByIdAsync(OrderDetailId);
                if (orderDetail is not null)
                {
                    var netQuantity = orderDetail.Quantity - ReturnQuantity;

                    if (netQuantity < 0)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Return quantity cannot exceed ordered quantity."
                        });
                    }

                    orderDetail.Quantity = netQuantity;
                    orderDetail.ReturnQuantity = ReturnQuantity;
                    orderDetail.OrdersNetAmount = netQuantity * orderDetail.UnitPrice;
                    orderDetail.OrdersTotalAmount = netQuantity * orderDetail.UnitPrice;

                    if (netQuantity == 0)
                    {
                        orderDetail.IsActive = false; 
                    }

                    var updateOrderDetail = await _orderDetailService.UpdateAsync(orderDetail);


                    var orderDetails = await _orderService.GetOrdersDetailByOrderId(orderDetail.OrdersId, SessionHelper.GetBranchId(_contextAccessor));
                    var activeOrderDetails = orderDetails.Where(x => x.Status != OrderStatus.Cancelled).ToList();
                    if (orderDetails.Count > 0)
                    {
                        decimal discountAmount = 0;
                        var order = await _orderService.GetByIdAsync(orderDetail.OrdersId);
                        if (order is not null)
                        {
                            discountAmount = order.OrdersDiscountAmount;
                        }

                        decimal subtotal = activeOrderDetails.Sum(x => x.OrdersTotalAmount);
                        decimal taxableAmount = subtotal - discountAmount;
                        decimal taxAmount = 0.13m * taxableAmount;
                        decimal orderTotalAmount = taxableAmount + taxAmount;

                        order.OrdersNetAmount = subtotal;
                        order.OrdersTaxAmount = taxAmount;
                        order.OrdersTotalAmount = orderTotalAmount;
                        await _orderService.UpdateAsync(order);

                        //Update return quantity in order return table
                        OrderReturnDto orderReturnDto = new OrderReturnDto();
                        orderReturnDto.OrdersId = orderDetail.OrdersId;
                        orderReturnDto.OrdersDetailId = orderDetail.OrdersDetailId;
                        orderReturnDto.Quantity = ReturnQuantity;
                        orderReturnDto.Reason = Reason;
                        await _service.CreateAsync(orderReturnDto);

                    }
                }
                return Json(new { success = true, message = $"Delivery Status Updated Succesfully of OrderDetails Id {OrderDetailId}" });
            }
            return Json(new { success = false, message = "Error Updating Delivery Status" });
        }
        catch (Exception)
        {

            throw;
        }
    }

    [HttpPost]
    [Route("ComplimentaryOrder")]
    public async Task<IActionResult> ComplimentaryOrder(int OrderDetailId, string Reason)
    {
        try
        {
            if (OrderDetailId > 0)
            {
                var orderDetail = await _orderDetailService.GetByIdAsync(OrderDetailId);
                if (orderDetail is not null)
                {
                    orderDetail.Status = OrderStatus.Complimentary;
                    orderDetail.OrdersTotalAmount = 0;
                    await _orderDetailService.UpdateAsync(orderDetail);
                    var orderDetails = await _orderService.GetOrdersDetailByOrderId(orderDetail.OrdersId, SessionHelper.GetBranchId(_contextAccessor));
                    var activeOrderDetails = orderDetails.Where(x => x.Status != OrderStatus.Cancelled).ToList();
                    if (orderDetails.Count > 0)
                    {
                        decimal discountAmount = 0;
                        var order = await _orderService.GetByIdAsync(orderDetail.OrdersId);
                        if (order is not null)
                        {
                            discountAmount = order.OrdersDiscountAmount;
                        }

                        decimal subtotal = activeOrderDetails.Sum(x => x.OrdersTotalAmount);
                        decimal taxableAmount = subtotal - discountAmount;
                        decimal taxAmount = 0.13m * taxableAmount;
                        decimal orderTotalAmount = taxableAmount + taxAmount;

                        order.OrdersNetAmount = subtotal;
                        order.OrdersTaxAmount = taxAmount;
                        order.OrdersTotalAmount = orderTotalAmount;
                        await _orderService.UpdateAsync(order);

                    }
                }
                return Json(new { success = true, message = $"Delivery Status Updated Succesfully of OrderDetails Id {OrderDetailId}" });
            }
            return Json(new { success = false, message = "Error Updating Delivery Status" });
        }
        catch (Exception)
        {

            throw;
        }
    }


















}