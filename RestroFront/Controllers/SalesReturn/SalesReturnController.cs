using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestaurantManagementSystem.Domain.Entities.SalesReturn;
using RestaurantManagementSystem.Web.Common;
using RestroFront.Helpers;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Bill;
using RestroFront.Models.Enums;

namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class SalesReturnController : Controller
{
    private readonly ISalesReturnService _service;
    private readonly IBillService _billService;
    private readonly IOrderService _orderService;
    private readonly IDateConversionService _dateConversionService;
    private readonly ILogger<SalesReturnController> _logger;
    private readonly MVCDropdownHelper _mVCDropdownHelper;
    public SalesReturnController(
        ISalesReturnService service, IBillService billService, ILogger<SalesReturnController> logger, IOrderService orderService, IDateConversionService dateConversionService, MVCDropdownHelper mVCDropdownHelper)
    {
        _service = service;
        _billService = billService;
        _logger = logger;
        _orderService = orderService;
        _dateConversionService = dateConversionService;
        _mVCDropdownHelper = mVCDropdownHelper;
    }

    [Permission(Permissions.SalesReturn.View)]
    [Route("SalesReturn")]
    public async Task<IActionResult> Index(
    DateTime? fromDate,
    DateTime? toDate,
    int? branchId,
    int? userId,
    bool? IsIrdSync,
    int? billId,
    string? billNo,
    string? salesReturnNumber,
    string? createdBy,
    int pageNumber = 1,
    int pageSize = 500)
    {
        try
        {
            var model = new SalesReturnListViewModel
            {
                FromDate = fromDate ?? DateTime.Today,
                ToDate = toDate ?? DateTime.Today,
                BranchId = branchId,
                UserId = userId,
                IsIrdSync = IsIrdSync,
                BillNo = billNo,
                SalesReturnNumber = salesReturnNumber
            };

            if (billId == 0)
            {
                billId = null;
            }

            var result = await _service.GetAllAsync(
                model.FromDate,
                model.ToDate,
                model.BranchId,
                model.UserId,
                model.IsIrdSync,
                billId,
                model.BillNo,
                model.SalesReturnNumber,
                createdBy,
                pageNumber,
                pageSize);

            model.SalesReturns = result.SalesReturns;
            model.Summary = result.Summary;

            ViewBag.Members =
                await _mVCDropdownHelper.GetStaffDropdownAsync(null, true);

            return View(model);
        }
        catch
        {
            throw;
        }
    }

    [Permission(Permissions.SalesReturn.Create)]
    public async Task<IActionResult> Create()
    {

        return View("SalesReturn");
    }

    [Permission(Permissions.SalesReturn.Edit)]
    public async Task<IActionResult> GetOrdersDetailByBillNo(string BillNo)
    {
        try
        {
            ModifyOrderDto model = new ModifyOrderDto();
            var bill = await _billService.GetByBillNoAsync(BillNo);
            //Check if SalesReturnExists for this Bill
            var salesReturn = await _service.GetByBillIdAsync(bill.BillId);

            if (salesReturn != null)
            {
                return Json(new
                {
                    success = true,
                    redirect = true,
                    url = Url.Action(
                        "EditSaleReturn",
                        "SalesReturn",
                        new
                        {
                            SaleReturnId = salesReturn.SalesReturnId,
                            OrdersId = bill.OrdersId
                        })
                });
            }
            model = await _orderService.GetAllOrderInfoByOrderId(bill.OrdersId);
            var filteredOrderDetails = model.OrderDetails.Where(od => od.Status == OrderStatus.Processing || od.Status == OrderStatus.Served).ToList();
            return Json(new { success = true, message = "Orders retrieved successfully", billId = bill.BillId, ordersId = model.Order.OrdersId, data = filteredOrderDetails, billInfo = bill });
        }
        catch (Exception)
        {

            throw;
        }
    }

    [Permission(Permissions.SalesReturn.Edit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
       [FromBody] SalesReturnDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        //Date Conversion
        var nepaliDate = await _dateConversionService.GetDateConversionAsync(DateTime.Today.Date);
        if (nepaliDate is null)
        {
            return Json(new
            {
                success = false,
                message = "Error Occured in Date Converstion. Please Contact System Administrator"
            });
        }
        model.FiscalYear = nepaliDate.FiscalYear;
        model.NepaliDate = nepaliDate.BSYear.ToString() + '.' + nepaliDate.BSMonth + '.' + nepaliDate.BSDay;

        var result =
            await _service.CreateAsync(model);

        if (!result.Success)
        {
            return Json(new { success = false, message = $"Failed To Create SalesReturn" });

        }

        return Json(new { success = true, message = $"SalesReturn {model.SalesReturnId} Created Successfully" });
    }


    [Permission(Permissions.SalesReturn.Edit)]
    [HttpGet]
    public async Task<IActionResult> EditSaleReturn(int SaleReturnId, int OrdersId)
    {
        try
        {

            ModifyOrderDto model = new ModifyOrderDto();
            int BranchId = 0;
            var salesReturn = await _service.GetByIdAsync(SaleReturnId);

            var salesReturnDetails =
                await _service.GetSalesReturnBySaleReturnId(
                    SaleReturnId,
                    BranchId);

            model =
                await _orderService.GetAllOrderInfoByOrderId(OrdersId);

            model.OrderDetails = model.OrderDetails
                .Where(x => x.Status == OrderStatus.Processing ||
                            x.Status == OrderStatus.Served)
                .ToList();

            model.SalesReturnDto = salesReturn;
            model.SalesReturnDetailDto = salesReturnDetails;

            return View("SalesReturnUpdate", model);
        }
        catch (Exception)
        {

            throw;
        }
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(
       [FromBody] SalesReturnDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        //Date Conversion
        var nepaliDate = await _dateConversionService.GetDateConversionAsync(DateTime.Today.Date);
        if (nepaliDate is null)
        {
            return Json(new
            {
                success = false,
                message = "Error Occured in Date Converstion. Please Contact System Administrator"
            });
        }
        model.FiscalYear = nepaliDate.FiscalYear;
        model.NepaliDate = nepaliDate.BSYear.ToString() + '.' + nepaliDate.BSMonth + '.' + nepaliDate.BSDay;

        var result =
            await _service.UpdateAsync(model);

        if (!result.Success)
        {
            return Json(new { success = false, message = $"Failed to Update Sales Return" });

        }


        return Json(new { success = true, message = $"SalesReturn {model.SalesReturnId} Created Successfully" });
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string model)
    {
        try
        {
            var SalesReturn =
                JsonConvert.DeserializeObject<SalesReturnDto>(model);

            if (SalesReturn == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid data."
                });
            }

            SalesReturn.ModifiedBy = User.Identity?.Name;

            SalesReturn.ModifiedDate = DateTime.Now;

            var result =
                await _service.UpdateAsync(SalesReturn);

            if (!result.Success)
            {
                return Json(new
                {
                    success = false,
                    message = "Update failed."
                });
            }

            return Json(new
            {
                success = true,
                message = "Menu Header updated successfully."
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

    [HttpPost]
    public async Task<IActionResult> Delete(int SalesReturnId)
    {
        try
        {
            if (SalesReturnId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid SalesReturn. Please Contact Support."
                });
            }
            var result = await _service.DeleteAsync(SalesReturnId);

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


    public async Task<IActionResult> getSalesReturnById(int id)
    {
        try
        {
            var SalesReturn = await _service.GetByIdAsync(id);
            return Json(new { success = true, message = "SalesReturn rerieved Successfully", data = SalesReturn });
        }
        catch (Exception)
        {

            throw;
        }
    }


    [HttpPost]
    public async Task<IActionResult> SyncSalesReturn(int salesReturnId)
    {
        var result = await _service.SyncSalesReturnAsync(salesReturnId);

        if (result == null)
        {
            return Json(new { success = false, message = "Sync failed." });
        }

        return Json(new { success = result.IrdSyncSuccess, message = result.IrdSyncMessage });
    }


}