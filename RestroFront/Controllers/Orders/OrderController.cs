using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagementSystem.Web.Common;
using RestaurantManagementSystem.Web.Helpers;
using RestaurantManagementSystem.Web.Services.Implementations;
using RestroFront.Helpers;
using RestroFront.Interfaces.FilterOrder;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.DTOs.Common;
using RestroFront.Models.DTOs.Orders;
using RestroFront.Models.Enums;
using System.Net.NetworkInformation;
using static RestaurantManagementSystem.Web.Common.Permissions;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace RestaurantManagementSystem.Web.Controllers;

[Authorize]

public class OrderController : Controller
{
    private readonly IOrderService _service;
    private readonly IMenuHeaderService _menuHeaderService;
    private readonly IMenuService _menu;
    private readonly ITableService _tableService;
    private readonly IOutletService _outletService;
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly IOrderDetailService _orderDetailService;
    private readonly IPaymentOptionsService _paymentOptionsService;
    private readonly IMenuVariationService _menuVariationService;
    private readonly IMenuAddonService _menuAddonService;
    private readonly IMenuToppingMappingService _menuToppingMappingService;
    private readonly MVCDropdownHelper _helper;
    private readonly INumberSequenceService _numberSequenceService;
    private readonly ITokenTypeService _tokenTypeService;
    private readonly IOrderFilterService _orderFilterService;
    private readonly IDateConversionService _dateConversionService;
    private readonly ISettingService _settingService;
    private readonly IMapper _mapper;
    public OrderController(
        IOrderService service, IMenuHeaderService menuHeaderService, IMenuService menu, MVCDropdownHelper helper, ITableService tableService, IOutletService outletService, IHttpContextAccessor contextAccessor, IPaymentOptionsService paymentOptionsService, IOrderDetailService orderDetailService, IMenuVariationService menuVariationService, IMenuAddonService menuAddonService, INumberSequenceService numberSequenceService, ITokenTypeService tokenTypeService, IOrderFilterService orderFilterService, IMenuToppingMappingService menuToppingMappingService, IDateConversionService dateConversionService, ISettingService settingService, IMapper mapper)
    {
        _service = service;
        _menuHeaderService = menuHeaderService;
        _menu = menu;
        _helper = helper;
        _tableService = tableService;
        _outletService = outletService;
        _contextAccessor = contextAccessor;
        _paymentOptionsService = paymentOptionsService;
        _orderDetailService = orderDetailService;
        _menuVariationService = menuVariationService;
        _menuAddonService = menuAddonService;
        _numberSequenceService = numberSequenceService;
        _tokenTypeService = tokenTypeService;
        _orderFilterService = orderFilterService;
        _menuToppingMappingService = menuToppingMappingService;
        _dateConversionService = dateConversionService;
        _settingService = settingService;
        _mapper = mapper;
    }

    //public async Task<IActionResult> Index(
    //    int page = 1,
    //    string? search = null)
    //{
    //    var result =
    //        await _service.GetAllAsync(
    //            page,
    //            10,
    //            search);

    //    return View("OrderLists");
    //}

    [Permission(Permissions.Orders.View)]
    public async Task<IActionResult> Index(int BranchId, int? OrderId = null, int? status = null, string? search = null)
    {
        try
        {
            OrderListResponseDto orderListDto = new();
            if (status == null)
            {
                status = 1; // default to all orders
            }
            var result = await _service.GetOrdersAsync(SessionHelper.GetBranchId(_contextAccessor), OrderId, status, search);
            orderListDto.Orders = result;
            if (result.Any())
            {
                orderListDto.Order = result.FirstOrDefault();
                if (orderListDto.Order is not null)
                {
                    //Complete Current Order Information Based on OrderId
                    orderListDto.ModifyOrderDto = await _service.GetAllOrderInfoByOrderId(orderListDto.Order.OrdersId);
                }

                // if no OrderId passed, select first order
                OrderId ??= orderListDto.Order.OrdersId;
                var defaultSelectedOrder = await _service.GetByIdAsync(OrderId.Value);
                if (defaultSelectedOrder is not null)
                {
                    orderListDto.OrderCalculation = defaultSelectedOrder;
                }
                if (OrderId.HasValue)
                {
                    var orderDetails =
                        await _service.GetOrdersDetailByOrderId(
                            OrderId.Value,
                            SessionHelper.GetBranchId(_contextAccessor));

                    orderListDto.OrdersDetail = orderDetails;
                }
                orderListDto.PaymentOptionsDto = (await _paymentOptionsService.GetAllAsync()).Items;

            }
            return View("OrderLists", orderListDto);


        }
        catch (Exception)
        {

            throw;
        }
    }

    [Permission(Permissions.Orders.TakeOrder)]
    public async Task<IActionResult> TakeOrder(int? OutletId = null)
    {
        try
        {
            TakeOrder takeOrder = new TakeOrder();
            var outletData = await _outletService.GetAllAsync();
            var tableData = await _tableService.GetAllAsync();
            if(OutletId is not null)
            {
                tableData.Items = tableData.Items.Where(x => x.OutletId == OutletId).ToList();
            }
            takeOrder.Outlet = outletData.Items;
            takeOrder.Table = tableData.Items;
            return View("TakeOrder", takeOrder);
        }
        catch (Exception)
        {

            throw;
        }
    }

    [Permission(Permissions.Orders.Create)]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        try
        {
            ViewBag.tableLists = await _helper.GetTablesDropdownAsync();
            ViewBag.OrderTypeLists = await _helper.GetOrderTypeDropdownAsync();
            var hierarchy = await _menu.GetAllMenuHierarchyAsync();
            var vm = new AddOrderViewModel
            {
                MenuTree = _menu.BuildMenuTree(hierarchy)
            };



            return View("Order", vm);

        }
        catch (Exception)
        {

            throw;
        }
    }


    [Permission(Permissions.Orders.Edit)]
    [HttpGet]
    public async Task<IActionResult> ModifyOrder(int OrderId)
    {
        try
        {
            if (OrderId <= 0)
                return NotFound($"Order Not Found For OrderId: {OrderId}");

            var addOrderViewModel = new AddOrderViewModel();

            var orderInfos = await _service.GetAllOrderInfoByOrderId(OrderId);
            if (orderInfos is not null && orderInfos.Order is not null)
            {
                addOrderViewModel.ordersDtos ??= new OrderandOrderDetailResponseDto(); // adjust to your actual wrapper type
                addOrderViewModel.ordersDtos.ModifyOrderDto = orderInfos;
            }

            // ✅ Same source as Create — guarantees Variations/Addons are attached per menu
            var menuHeaderLists = await _menuHeaderService.GetAllAsync();

            var hierarchy = await _menu.GetAllMenuHierarchyAsync();
            addOrderViewModel.MenuTree = _menu.BuildMenuTree(hierarchy);
            addOrderViewModel.MenuHeader = menuHeaderLists.Items.ToList();

            ViewBag.OrderTypeLists = await _helper.GetOrderTypeDropdownAsync();
            ViewBag.tableLists = await _helper.GetTablesDropdownAsync(
                addOrderViewModel.ordersDtos?.ModifyOrderDto?.Order?.TableId, false, true);

            return View("OrderUpdate", addOrderViewModel);
        }
        catch (Exception)
        {
            throw;
        }
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] OrdersDto model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine(error.ErrorMessage);
                }
                return Json(new { success = false, message = $"Order Creation Failed. Please Select the required Fields" });
            }

            if (model.TableId <= 0)
            {
                return Json(new { success = false, message = $"Invalid Table Selection. Please Select Table" });
            }
            if (model.OrderType != OrderType.InHouse && model.OrderType != OrderType.TakeAway)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid OrderType. Please select a valid OrderType."
                });
            }

            if (model.OrdersDetails == null || !model.OrdersDetails.Any())
            {
                return Json(new { success = false, message = "Order must contain at least one item." });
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

            var numberSequence = await _numberSequenceService.GetByPrefixAsync("ORD");
            if (numberSequence == null)
            {
                return Json(new { success = false, message = $"Order Creation Failed. Please Contact System Administrator" });
            }
            numberSequence.CurrentNumber += 1;
            model.OrderNo = numberSequence?.Prefix + '-' + numberSequence?.CurrentNumber.ToString("D5");

            //=========================================================
            // Step 1: Resolve TokenTypeId for every order detail
            // via its Menu (dynamic - works for KOT, BOT, COT, or any
            // future token type without code changes)
            //=========================================================
            foreach (var order in model.OrdersDetails)
            {
                var menu = await _menu.GetByIdAsync(order.MenuId);
                if (menu == null)
                {
                    return Json(new { success = false, message = $"Invalid Menu Selected (MenuId: {order.MenuId})." });
                }

                if (menu.TokenTypeId == null || menu.TokenTypeId <= 0)
                {
                    return Json(new { success = false, message = $"Menu '{menu.Name}' does not have a Token Type configured." });
                }

                order.TokenTypeId = menu.TokenTypeId;
            }

            //=========================================================
            // Step 2: Group items by TokenTypeId (KOT/BOT/COT/etc.)
            // and generate ONE token number per group per order,
            // shared across all items belonging to that group.
            //=========================================================
            var groupedByTokenType = model.OrdersDetails
                .GroupBy(d => d.TokenTypeId)
                .ToList();

            var updatedTokenSequences = new List<NumberSequenceDto>(); // adjust type to your actual entity name

            foreach (var group in groupedByTokenType)
            {
                var tokenType = await _tokenTypeService.GetByIdAsync(group.Key.Value);
                if (tokenType == null)
                {
                    return Json(new { success = false, message = $"Invalid Token Type configured for one or more Menu items." });
                }

                var prefix = tokenType.Name.Trim().ToUpper(); // e.g. "KOT", "BOT", "COT"

                var tokenTypeSequence = await _numberSequenceService.GetByPrefixAsync(prefix);
                if (tokenTypeSequence == null)
                {
                    return Json(new { success = false, message = $"Number sequence not configured for '{prefix}'. Please contact System Administrator." });
                }

                tokenTypeSequence.CurrentNumber += 1;

                var padding = tokenTypeSequence.PaddingLength > 0 ? tokenTypeSequence.PaddingLength : 5;
                var tokenNo = $"{tokenTypeSequence.Prefix}-{tokenTypeSequence.CurrentNumber.ToString("D" + padding)}";

                foreach (var order in group)
                {
                    order.TokenNo = tokenNo;
                    order.Status = OrderStatus.Processing;
                }

                updatedTokenSequences.Add(tokenTypeSequence);
            }

            //=========================================================
            // Step 3: Persist the order
            //=========================================================
            var result = await _service.CreateAsync(model);

            if (!result)
            {
                TempData["Error"] = "Failed to create Order.";
                return View(model);
            }

            //Update Sequence Number for Order
            await _numberSequenceService.UpdateAsync(numberSequence);

            //Update Sequence Numbers for every Token Type used in this order
            foreach (var seq in updatedTokenSequences)
            {
                await _numberSequenceService.UpdateAsync(seq);
            }

            //Update Table Is Occupied Status
            var tableInfo = await _tableService.GetByIdAsync(model.TableId);
            if (tableInfo is not null)
            {
                tableInfo.IsOccupied = true;
                var updateTableStatus = await _tableService.UpdateAsync(tableInfo);
            }

            TempData["Success"] = "Order created successfully.";

            return Json(new { success = true, message = "Order Created Successfully." });
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var data =
            await _service.GetByIdAsync(id);

        if (data == null)
        {
            return NotFound();
        }

        var vm = new OrderViewModel
        {
            OrdersId = data.OrdersId,
        };

        return View(vm);
    }

    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public async Task<IActionResult> Edit([FromBody] OrdersDto model)
    //{
    //    try
    //    {
    //        if (!ModelState.IsValid)
    //        {
    //            return View(model);
    //        }

    //        //Date Conversion
    //        var nepaliDate = await _dateConversionService.GetDateConversionAsync(DateTime.Today.Date);
    //        if (nepaliDate is null)
    //        {
    //            return Json(new
    //            {
    //                success = false,
    //                message = "Error Occured in Date Converstion. Please Contact System Administrator"
    //            });
    //        }
    //        model.FiscalYear = nepaliDate.FiscalYear;
    //        model.NepaliDate = nepaliDate.BSYear.ToString() + '.' + nepaliDate.BSMonth + '.' + nepaliDate.BSDay;



    //        foreach (var od in model.OrdersDetails.Where(x => x.OrdersDetailId > 0))
    //        {
    //            var orderDetail = await _orderDetailService.GetByIdAsync(od.OrdersDetailId);
    //            od.Status = orderDetail.Status;
    //            od.TokenNo = orderDetail.TokenNo;
    //        }

    //        foreach (var od in model.OrdersDetails.Where(x => x.OrdersDetailId == 0))
    //        {
    //            var tokenTypeSequence =
    //                           await _numberSequenceService.GetByPrefixAsync("ODT");

    //            tokenTypeSequence.CurrentNumber += 1;
    //            od.TokenNo = tokenTypeSequence?.Prefix + '-' + tokenTypeSequence?.CurrentNumber.ToString("D5");
    //            await _numberSequenceService.UpdateAsync(tokenTypeSequence);

    //            od.Status = OrderStatus.Processing;
    //        }


    //        var result =
    //            await _service.UpdateAsync(model);

    //        if (!result)
    //        {
    //            TempData["Error"] =
    //                "Update failed.";

    //            return Json(new { success = false, message = $"Order Updated failed of OrderId:{model.OrdersId}" });

    //        }

    //        TempData["Success"] =
    //            "Updated successfully.";

    //        return Json(new { success = true, message = $"Order Updated Successfully of OrderId:{model.OrdersId}" });
    //    }
    //    catch (Exception)
    //    {

    //        throw;
    //    }
    //}

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromBody] OrdersDto model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine(error.ErrorMessage);
                }
                return Json(new { success = false, message = $"Order Creation Failed. Please Select the required Fields" });
            }

            //var order = await _service.GetByIdAsync(model.OrdersId);

            //_mapper.Map(model, order);
            // Date Conversion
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

            // Existing details keep their original status/token — untouched
            foreach (var od in model.OrdersDetails.Where(x => x.OrdersDetailId > 0))
            {
                var orderDetail = await _orderDetailService.GetByIdAsync(od.OrdersDetailId);
                od.Status = orderDetail.Status;
                od.TokenNo = orderDetail.TokenNo;
            }

            var newDetails = model.OrdersDetails.Where(x => x.OrdersDetailId == 0).ToList();
            var updatedTokenSequences = new List<NumberSequenceDto>();

            if (newDetails.Any())
            {
                //=========================================================
                // Step 1: Resolve TokenTypeId for every NEW order detail
                // via its Menu.
                //=========================================================
                foreach (var od in newDetails)
                {
                    var menu = await _menu.GetByIdAsync(od.MenuId);
                    if (menu == null)
                    {
                        return Json(new { success = false, message = $"Invalid Menu Selected (MenuId: {od.MenuId})." });
                    }

                    if (menu.TokenTypeId == null || menu.TokenTypeId <= 0)
                    {
                        return Json(new { success = false, message = $"Menu '{menu.Name}' does not have a Token Type configured." });
                    }

                    od.TokenTypeId = menu.TokenTypeId;
                }

                //=========================================================
                // Step 2: Group NEW items by TokenTypeId and generate ONE
                // token number per group, shared across new items in it.
                //=========================================================
                var groupedByTokenType = newDetails.GroupBy(d => d.TokenTypeId).ToList();

                foreach (var group in groupedByTokenType)
                {
                    var tokenType = await _tokenTypeService.GetByIdAsync(group.Key.Value);
                    if (tokenType == null)
                    {
                        return Json(new { success = false, message = "Invalid Token Type configured for one or more Menu items." });
                    }

                    var prefix = tokenType.Name.Trim().ToUpper();

                    var tokenTypeSequence = await _numberSequenceService.GetByPrefixAsync(prefix);
                    if (tokenTypeSequence == null)
                    {
                        return Json(new { success = false, message = $"Number sequence not configured for '{prefix}'. Please contact System Administrator." });
                    }

                    tokenTypeSequence.CurrentNumber += 1;
                    var padding = tokenTypeSequence.PaddingLength > 0 ? tokenTypeSequence.PaddingLength : 5;
                    var tokenNo = $"{tokenTypeSequence.Prefix}-{tokenTypeSequence.CurrentNumber.ToString("D" + padding)}";

                    foreach (var od in group)
                    {
                        od.TokenNo = tokenNo;
                        od.Status = OrderStatus.Processing;
                    }

                    updatedTokenSequences.Add(tokenTypeSequence);
                }
            }

            //=========================================================
            // Step 3: Persist the order
            //=========================================================
            var result = await _service.UpdateAsync(model);

            if (!result)
            {
                TempData["Error"] = "Update failed.";
                return Json(new { success = false, message = $"Order Updated failed of OrderId:{model.OrdersId}" });
            }

            // Only commit sequence increments once the save succeeded
            foreach (var seq in updatedTokenSequences)
            {
                await _numberSequenceService.UpdateAsync(seq);
            }

            TempData["Success"] = "Updated successfully.";
            return Json(new { success = true, message = $"Order Updated Successfully of OrderId:{model.OrdersId}" });
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<IActionResult> TakeOrderByTableId(int TableId)
    {
        try
        {
            //OrdersDto orders = new();
            //orders.TableId = TableId;
            //return View("Order",orders);
            ViewBag.tableLists = await _helper.GetTablesDropdownAsync(TableId); 
            ViewBag.OrderTypeLists = await _helper.GetOrderTypeDropdownAsync();
            var hierarchy = await _menu.GetAllMenuHierarchyAsync();
            var vm = new AddOrderViewModel
            {
                MenuTree = _menu.BuildMenuTree(hierarchy)
            };



            return View("Order", vm);
        }
        catch (Exception)
        {

            throw;
        }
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

    public async Task<IActionResult> FilterMenuLists(string searchText, int? menuHeaderId)
    {
        try
        {
            var hierarchy = await _menu.GetAllMenuHierarchyAsync();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.Trim();

                var matchedMenuIds = new List<int>();

                // Menu name
                matchedMenuIds.AddRange(
                    hierarchy.MenuDtos
                        .Where(x =>
                            !string.IsNullOrEmpty(x.Name) &&
                            x.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                        .Select(x => x.MenuId));

                // Variation
                matchedMenuIds.AddRange(
                    hierarchy.MenuVariationDtos
                        .Where(x =>
                            !string.IsNullOrEmpty(x.Name) &&
                            x.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                        .Select(x => x.MenuId ?? 0));

                // Addon
                matchedMenuIds.AddRange(
                    hierarchy.MenuAddonDtos
                        .Where(x =>
                            !string.IsNullOrEmpty(x.Name) &&
                            x.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                        .Select(x => x.MenuId ?? 0));

                // Header
                var matchedHeaderIds = hierarchy.MenuHeaderDtos
                    .Where(x =>
                        !string.IsNullOrEmpty(x.Title) &&
                        x.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                    .Select(x => x.MenuHeaderId)
                    .ToList();

                // Include all menus under matching headers
                matchedMenuIds.AddRange(
                    hierarchy.MenuDtos
                        .Where(x => matchedHeaderIds.Contains(x.MenuHeaderId))
                        .Select(x => x.MenuId));

                matchedMenuIds = matchedMenuIds
                    .Distinct()
                    .ToList();

                // Filter Menus
                hierarchy.MenuDtos = hierarchy.MenuDtos
                    .Where(x => matchedMenuIds.Contains(x.MenuId))
                    .ToList();

                // Filter Variations
                hierarchy.MenuVariationDtos = hierarchy.MenuVariationDtos
                    .Where(x => x.MenuId.HasValue &&
                                matchedMenuIds.Contains(x.MenuId.Value))
                    .ToList();

                // Filter Addons
                hierarchy.MenuAddonDtos = hierarchy.MenuAddonDtos
                    .Where(x => x.MenuId.HasValue &&
                                matchedMenuIds.Contains(x.MenuId.Value))
                    .ToList();

                // Filter Headers
                var remainingHeaderIds = hierarchy.MenuDtos
                    .Select(x => x.MenuHeaderId)
                    .Distinct()
                    .ToList();

                hierarchy.MenuHeaderDtos = hierarchy.MenuHeaderDtos
                    .Where(x => remainingHeaderIds.Contains(x.MenuHeaderId))
                    .ToList();
            }

            if (menuHeaderId.HasValue)
            {
                hierarchy.MenuHeaderDtos = hierarchy.MenuHeaderDtos
                    .OrderByDescending(x => x.MenuHeaderId == menuHeaderId.Value)
                    .ToList();
            }

            var tree = _menu.BuildMenuTree(hierarchy);

            return Json(new
            {
                success = true,
                data = tree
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

    public async Task<IActionResult> FilterMenuListsOld(string searchText)
    {
        try
        {
            var menuLists = await _menu.GetAllAsync();
            var menuHeaderLists = await _menuHeaderService.GetAllAsync();

            if (menuLists == null || menuLists.Items.Count == 0)
            {
                return Json(new { success = false, message = "No menu found" });
            }

            IEnumerable<MenuDto> filteredMenus = Enumerable.Empty<MenuDto>();

            // 🔥 CASE 1: Search in Menu first
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filteredMenus = menuLists.Items
                    .Where(x => x.Name != null &&
                                x.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase));
            }
            else
            {
                filteredMenus = menuLists.Items;
            }

            // 🔥 If menu not found → fallback to menuheader search
            if (!filteredMenus.Any() && !string.IsNullOrWhiteSpace(searchText))
            {
                var matchedHeaders = menuHeaderLists.Items
                    .Where(x => x.Title != null &&
                                x.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                    .Select(x => x.MenuHeaderId)
                    .ToList();

                filteredMenus = menuLists.Items
                    .Where(x => matchedHeaders.Contains(x.MenuHeaderId));
            }

            // 🔥 GROUP HERE (VERY IMPORTANT)
            var groupedData = filteredMenus
                .GroupBy(x => x.MenuHeaderId)
                .Select(g => new MenuGroupDto
                {
                    MenuHeaderId = g.Key,
                    Title = menuHeaderLists.Items
                                .FirstOrDefault(h => h.MenuHeaderId == g.Key)?.Title ?? "",
                    Items = g.ToList()
                })
                .ToList();

            return Json(new
            {
                success = true,
                data = groupedData,
                message = "Menu Filtered Successfully"
            });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [Route("LoadOrderByOrderId")]
    public async Task<IActionResult> LoadOrderByOrderId(int OrderId)
    {
        try
        {
            var order = await _service.GetByIdAsync(OrderId);
            return Json(new { success = true, data = order });
        }
        catch (Exception)
        {

            throw;
        }
    }



    [HttpGet]
    public async Task<IActionResult> GetOrderDetailsByOrderId(int? OrderId = null)
    {
        try
        {
            if (!OrderId.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "OrderId is required"
                });
            }

            OrderandOrderDetailResponseDto orderListDto = new();

            var order = await _service.GetByIdAsync(OrderId.Value);

            if (order is null)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to Retrieve Data",
                    data = ""
                });
            }

            orderListDto.OrderCalculation = order;

            var branchId = SessionHelper.GetBranchId(_contextAccessor);

            var orderDetail =
                await _service.GetOrdersDetailByOrderId(
                    OrderId.Value,
                    branchId);

            orderListDto.OrdersDetail = orderDetail;

            return Json(new
            {
                success = true,
                message = "Data Retrieved Successfully",
                data = orderListDto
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



    [HttpGet("GetVariationsandAddons")]
    public async Task<IActionResult> GetVariationsandAddons(int MenuId)
    {
        try
        {
            VariationandAddonDto variationandAddonDto = new();
            var getMenuVariations = await _menuVariationService.GetByMenuIdAsync(MenuId);
            var getMenuAddons = await _menuAddonService.GetByMenuIdAsync(MenuId);
            if (getMenuVariations is not null)
            {
                variationandAddonDto.Variations = getMenuVariations;
            }

            if (getMenuAddons is not null)
            {
                variationandAddonDto.Addons = getMenuAddons;
            }
            return Json(new
            {
                success = true,
                message = "Data Retrieved Successfully",
                data = variationandAddonDto
            });

        }
        catch (Exception ex)
        {

            throw;
        }
    }


    [HttpGet("CheckIfVariationsExists")]
    public async Task<IActionResult> CheckIfVariationsExists(int MenuId)
    {
        try
        {
            bool isExists = true;
            VariationandAddonDto variationandAddonDto = new();
            var getMenuToppings = await _menuToppingMappingService.GetMenuToppingMappingByMenuId(MenuId);
            if (getMenuToppings is not null && getMenuToppings.Count() == 0)
            {
                isExists = false;
            }

            return Json(new
            {
                success = true,
                message = "Data Retrieved Successfully",
                data = isExists
            });

        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<IActionResult> Pos(int BranchId, int? OrderId = null, int? status = null, string? search = null)
    {
        try
        {
            OrderListResponseDto orderListDto = new();

            if (status == null)
            {
                status = 1; // default to all orders
            }
            var result = await _service.GetOrdersAsync(SessionHelper.GetBranchId(_contextAccessor), OrderId, status, search);
            orderListDto.Orders = result;
            if (result.Any())
            {
                orderListDto.Order = result.FirstOrDefault();

                if (orderListDto.Order is not null)
                {
                    //Complete Current Order Information Based on OrderId
                    orderListDto.ModifyOrderDto = await _service.GetAllOrderInfoByOrderId(orderListDto.Order.OrdersId);
                }

                // if no OrderId passed, select first order
                OrderId ??= orderListDto.Order.OrdersId;
                var defaultSelectedOrder = await _service.GetByIdAsync(OrderId.Value);
                if (defaultSelectedOrder is not null)
                {
                    orderListDto.OrderCalculation = defaultSelectedOrder;
                }
                if (OrderId.HasValue)
                {
                    var orderDetails =
                        await _service.GetOrdersDetailByOrderId(
                            OrderId.Value,
                            SessionHelper.GetBranchId(_contextAccessor));

                    orderListDto.OrdersDetail = orderDetails;
                }
                orderListDto.PaymentOptionsDto = (await _paymentOptionsService.GetAllAsync()).Items;

            }
            var settingIsMenuVatInclusive = await _settingService.GetByValueAsync("IsMenuVatInclusive");
            if (settingIsMenuVatInclusive is not null)
            {
                ViewBag.IsMenuVatInclusive = bool.Parse(settingIsMenuVatInclusive.Value);
            }
            return View("POS", orderListDto);
        }
        catch (Exception)
        {

            throw;
        }
    }

    [Route("GetAllConfirmedOrders")]
    public async Task<IActionResult> GetAllConfirmedOrders(int? OrderId = null, int? status = null, string? search = null)
    {
        try
        {
            if (status == null)
            {
                status = 1; // default to all orders
            }
            var result = await _service.GetOrdersAsync(SessionHelper.GetBranchId(_contextAccessor), null, status, search);
            var filterOrderLists = result.Where(x => x.OrdersId != OrderId);
            return Json(new { success = true, message = "Data Retrieved Successfully", data = filterOrderLists });
        }
        catch (Exception)
        {
            throw;
        }
    }


    //Merge Order

    [Route("CreateMergeOrder")]
    public async Task<IActionResult> CreateMergeOrder(int CurrentOrderId, int SelectedOrderId)
    {
        try
        {
            var OrderDetailsByCurrentOrderId = await _service.GetOrdersDetailByOrderId(CurrentOrderId, SessionHelper.GetBranchId(_contextAccessor));
            if (OrderDetailsByCurrentOrderId.Any() && OrderDetailsByCurrentOrderId is not null)
            {
                foreach (var od in OrderDetailsByCurrentOrderId)
                {
                    var orderDetail = await _orderDetailService.GetByIdAsync(od.OrdersDetailId);
                    if (orderDetail is not null)
                    {
                        orderDetail.OrdersId = SelectedOrderId;
                        var updateOrderDetail = await _orderDetailService.UpdateAsync(orderDetail);
                    }
                }

                // Calculate Total Amount of Order For Merge
                var orderDetailsBySelectedOrderId = await _service.GetOrdersDetailByOrderId(
                    SelectedOrderId,
                    SessionHelper.GetBranchId(_contextAccessor));

                if (orderDetailsBySelectedOrderId != null && orderDetailsBySelectedOrderId.Any())
                {
                    var filterSelectedOrderDetails = orderDetailsBySelectedOrderId
                        .Where(x => x.Status != OrderStatus.Complimentary &&
                                    x.Status != OrderStatus.Cancelled);

                    decimal netAmount = filterSelectedOrderDetails.Sum(x => x.OrdersTotalAmount);

                    var SelectedOrder = await _service.GetByIdAsync(SelectedOrderId);

                    if (SelectedOrder != null)
                    {
                        decimal discountAmt = SelectedOrder.OrdersDiscountAmount;
                        decimal taxableAmt = netAmount - discountAmt;
                        decimal taxAmt = Math.Round(taxableAmt * 0.13m, 2);
                        decimal totalAmt = Math.Round(taxableAmt + taxAmt, 2);

                        SelectedOrder.OrdersNetAmount = Math.Round(netAmount, 2);
                        SelectedOrder.OrdersDiscountAmount = Math.Round(discountAmt, 2);
                        SelectedOrder.OrdersTaxAmount = taxAmt;
                        SelectedOrder.OrdersTotalAmount = totalAmt;

                        await _service.UpdateAsync(SelectedOrder);
                    }
                }

                //Updating CurrentOrderId
                var order = await _service.GetByIdAsync(CurrentOrderId);
                if (order is not null)
                {
                    order.Status = OrderStatus.Cancelled;
                    order.isMergeOrder = true;
                    order.MergedParentOrderId = SelectedOrderId;
                    var updateOrder = await _service.UpdateAsync(order);
                    if (updateOrder)
                    {
                        var table = await _tableService.GetByIdAsync(order.TableId);
                        if (table is not null)
                        {
                            table.IsOccupied = false;
                            var updateTable = await _tableService.UpdateAsync(table);
                        }
                    }
                }
                return Json(new { success = true, message = "Data Retrieved Successfully", data = OrderDetailsByCurrentOrderId });
            }
            return Json(new { success = true, message = "Data Retrieved Successfully", data = OrderDetailsByCurrentOrderId });

        }
        catch (Exception)
        {
            throw;
        }
    }

    [Route("GetOrderDetailsByOrderId")]
    public async Task<IActionResult> GetOrderDetailsByOrderId(int OrderId)
    {
        try
        {
            if (OrderId > 0)
            {
                var order = await _service.GetAllOrderInfoByOrderId(OrderId);
                var table = await _tableService.GetAllAsync();
                //var filtertable = table.Items.Where(x => x.IsOccupied == true);
                return Json(new { success = true, message = "Data Retrieved Successfully", orderData = order, filterTable = table });
            }
            return Json(new { success = false, message = "Error Occured While Fetching Data" });
        }
        catch (Exception)
        {

            throw;
        }
    }


    [Route("GetOrderDetailsByOrderIdForOrderCancel")]
    public async Task<IActionResult> GetOrderDetailsByOrderIdForOrderCancel(int OrderId)
    {
        try
        {
            if (OrderId > 0)
            {
                var order = await _service.GetAllOrderInfoByOrderId(OrderId);
                var filterOrderDetails = order.OrderDetails.Where(x => x.Status != OrderStatus.Cancelled && x.Status != OrderStatus.Complimentary && x.IsActive != false);
                order.OrderDetails = filterOrderDetails.ToList();
                var table = await _tableService.GetAllAsync();
                //var filtertable = table.Items.Where(x => x.IsOccupied == true);
                return Json(new { success = true, message = "Data Retrieved Successfully", orderData = order, filterTable = table });
            }
            return Json(new { success = false, message = "Error Occured While Fetching Data" });
        }
        catch (Exception)
        {

            throw;
        }
    }

    [Route("SplitOrder")]
    public async Task<IActionResult> SplitOrder(int OrderId)
    {
        try
        {
            if (OrderId > 0)
            {
                var order = await _service.GetAllOrderInfoByOrderId(OrderId);
                var table = await _tableService.GetAllAsync();
                //var filtertable = table.Items.Where(x => x.IsOccupied == true);
                return Json(new { success = true, message = "Data Retrieved Successfully", orderData = order, filterTable = table });
            }
            return Json(new { success = false, message = "Error Occured While Fetching Data" });
        }
        catch (Exception)
        {

            throw;
        }
    }


    [HttpPost]
    public async Task<IActionResult> SplitOrder([FromBody] SplitOrderDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Invalid data provided" });
            }
            var response = await _service.SplitOrder(dto);
            return Json(response);
        }
        catch (Exception)
        {

            throw;
        }
    }

    [Route("GetOrderByOrderId")]
    public async Task<IActionResult> GetOrderByOrderId(int OrderId)
    {
        try
        {
            if (OrderId > 0)
            {
                var order = await _service.GetByIdAsync(OrderId);
                return Json(new { success = true, message = "Data Retrieved Successfully", data = order });
            }
            return Json(new { success = false, message = "Error Occured While Fetching Data" });
        }
        catch (Exception)
        {

            throw;
        }
    }

    [Route("UpdateOrderByOrderId")]
    public async Task<IActionResult> UpdateOrderByOrderId(
    [FromBody] UpdateOrderDiscountDto model)
    {
        try
        {
            if (model.OrderId <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid Order"
                });
            }

            var order = await _service.GetByIdAsync(model.OrderId);

            if (order == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Order not found"
                });
            }

            order.OrdersNetAmount = model.SubTotalAmount;
            order.OrdersDiscountAmount = model.DiscountAmount;
            order.OrdersTaxAmount = model.TaxAmount;
            order.OrdersNetAmountIncTax = Convert.ToDecimal(model.SubTotalAmount) + Convert.ToDecimal(model.TaxAmount);
            order.OrdersTotalAmount = model.GrandTotalAmount;

            await _service.UpdateAsync(order);

            return Json(new
            {
                success = true,
                message = "Discount updated successfully"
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
    [Route("UpdateOrderDetailsDeliveryStatus")]
    public async Task<IActionResult> UpdateOrderDetailsDeliveryStatus([FromBody] List<int> selectedOrderDetailIds)
    {
        try
        {
            int OrderId = 0;
            if (selectedOrderDetailIds.Count > 0)
            {
                foreach (var od in selectedOrderDetailIds)
                {
                    var orderDetails = await _orderDetailService.GetByIdAsync(od);
                    if (orderDetails is not null)
                    {
                        OrderId = orderDetails.OrdersId;
                        orderDetails.Status = OrderStatus.Served;
                        var updateOrderDetail = await _orderDetailService.UpdateAsync(orderDetails);
                    }
                }
                return Json(new { success = true, orderid = OrderId, message = $"Delivery Status Updated Succesfully of OrderDetails Id{selectedOrderDetailIds}" });
            }
            return Json(new { success = false, message = "Error Updating Delivery Status" });
        }
        catch (Exception)
        {

            throw;
        }
    }

    //[HttpPost]
    //[Route("CancelOrderDetailItem")]
    //public async Task<IActionResult> CancelOrderDetailItem(int OrderDetailId, string CancelReason)
    //{
    //    try
    //    {
    //        if (OrderDetailId > 0)
    //        {
    //            var orderDetail = await _orderDetailService.GetByIdAsync(OrderDetailId);
    //            if (orderDetail is not null)
    //            {
    //                orderDetail.Status = OrderStatus.Cancelled;
    //                orderDetail.CancellationRemarks = CancelReason;
    //                await _orderDetailService.UpdateAsync(orderDetail);
    //                var orderDetails = await _service.GetOrdersDetailByOrderId(orderDetail.OrdersId, SessionHelper.GetBranchId(_contextAccessor));
    //                var activeOrderDetails = orderDetails.Where(x => x.Status != OrderStatus.Cancelled).ToList();
    //                if (orderDetails.Count > 0)
    //                {
    //                    decimal discountAmount = 0;
    //                    var order = await _service.GetByIdAsync(orderDetail.OrdersId);
    //                    if (order is not null)
    //                    {
    //                        discountAmount = order.OrdersDiscountAmount;
    //                    }

    //                    decimal subtotal = activeOrderDetails.Sum(x => x.OrdersTotalAmount);
    //                    decimal taxableAmount = subtotal - discountAmount;
    //                    decimal taxAmount = 0.13m * taxableAmount;
    //                    decimal orderTotalAmount = taxableAmount + taxAmount;

    //                    order.OrdersNetAmount = subtotal;
    //                    order.OrdersTaxAmount = taxAmount;
    //                    order.OrdersTotalAmount = orderTotalAmount;
    //                    await _service.UpdateAsync(order);

    //                }
    //            }
    //            return Json(new { success = true, message = $"Delivery Status Updated Succesfully of OrderDetails Id {OrderDetailId}" });
    //        }
    //        return Json(new { success = false, message = "Error Updating Delivery Status" });
    //    }
    //    catch (Exception)
    //    {

    //        throw;
    //    }



    //}

    [HttpPost]
    public async Task<IActionResult> CancelOrderDetailItem([FromBody] OrderCancellationDto dto)
    {
        try
        {
            var result = await _service.OrderCancellation(dto);

            if (result)
            {
                return Json(new
                {
                    success = true,
                    message = "Item Cancelled Successfully"
                });
            }


            return Json(new
            {
                success = false,
                message = "Failed"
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
    public async Task<IActionResult> CreateComplimentary([FromBody] ComplimentaryCreateDto dto)
    {
        try
        {
            var result = await _service.CreateComplimentary(dto);

            if (result)
            {
                return Json(new
                {
                    success = true,
                    message = "Item marked complimentary"
                });
            }


            return Json(new
            {
                success = false,
                message = "Failed"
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

    //Filter Orders Based on OrderNo,TableName,Status

    [Route("getOrderFilters")]
    public async Task<IActionResult> getOrderFilters(DateTime? FromDate, DateTime? ToDate, int? branchId, string? searchString, int? Status, int? OrderType)
    {
        try
        {
            FromDate = FromDate ?? DateTime.Today;
            ToDate = ToDate ?? DateTime.Today;
            var filterOrder = await _orderFilterService.GetOrderFilter(FromDate, ToDate, branchId, searchString, Status, OrderType);
            return Json(new { success = true, data = filterOrder });
        }
        catch (Exception)
        {

            throw;
        }
    }


    //function reprint(orderId)
    //{
    //$.post("/Order/reprint/" + orderId, function(res) {
    //        if (res.success)
    //        {
    //            alert("Reprint queued");
    //        }
    //    });
    //}

}