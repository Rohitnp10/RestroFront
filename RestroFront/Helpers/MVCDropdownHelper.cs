using Microsoft.AspNetCore.Mvc.Rendering;
using RestroFront.Interfaces.Setup;
using RestroFront.Models.Enums;

public class MVCDropdownHelper
{
    private readonly IMenuHeaderService _menuHeaderService;
    private readonly ITokenTypeService _tokenTypeService;
    private readonly IOutletService _outletService;
    private readonly ITableService _tableService;
    private readonly IPaymentOptionsService _paymentOptionsService;
    private readonly IRoleService _roleService;
    private readonly IEpayService _payService;
    private readonly ISupplierService _supplierService;
    private readonly IBankService _bankService;
    private readonly IDebtorService _debtorService;
    private readonly IStaffService _staffService;
    private readonly IMenuService _menuService;
    public MVCDropdownHelper(
        IMenuHeaderService menuHeaderService,
        ITokenTypeService tokenTypeService,
        IOutletService outletService,
        ITableService tableService,
        IPaymentOptionsService paymentOptionsService,
        IRoleService roleService,
        IEpayService payService,
        ISupplierService supplierService,
        IBankService bankService,
        IDebtorService debtorService,
        IStaffService staffService,
        IMenuService menuService)
    {
        _menuHeaderService = menuHeaderService;
        _tokenTypeService = tokenTypeService;
        _outletService = outletService;
        _tableService = tableService;
        _paymentOptionsService = paymentOptionsService;
        _roleService = roleService;
        _payService = payService;
        _supplierService = supplierService;
        _bankService = bankService;
        _debtorService = debtorService;
        _staffService = staffService;
        _menuService = menuService;
    }

    // MENU HEADER DROPDOWN
    public async Task<SelectList> GetMenuHeaderDropdownAsync(int? selectedId = null, bool includeBlank = false)
    {
        var data = await _menuHeaderService.GetAllAsync();

        var list = data.Items.Select(x => new SelectListItem
        {
            Text = x.Title,
            Value = x.MenuHeaderId.ToString(),
            Selected = selectedId.HasValue && x.MenuHeaderId == selectedId
        }).ToList();

        if (includeBlank)
        {
            list.Insert(0, new SelectListItem
            {
                Text = "-- Select Menu Header --",
                Value = "",
                Selected = !selectedId.HasValue
            });
        }

        return new SelectList(list, "Value", "Text", selectedId);
    }

    // TOKEN TYPE DROPDOWN
    public async Task<SelectList> GetTokenTypeDropdownAsync(int? selectedId = null, bool includeBlank = false)
    {
        var data = await _tokenTypeService.GetAllAsync();

        var list = data.Items.Select(x => new SelectListItem
        {
            Text = x.Name,
            Value = x.TokenTypeId.ToString(),
            Selected = selectedId.HasValue && x.TokenTypeId == selectedId
        }).ToList();

        if (includeBlank)
        {
            list.Insert(0, new SelectListItem
            {
                Text = "-- Select Token Type --",
                Value = "",
                Selected = !selectedId.HasValue
            });
        }

        return new SelectList(list, "Value", "Text", selectedId);
    }

    // OUTLET DROPDOWN (example)
    public async Task<SelectList> GetOutletDropdownAsync(int? selectedId = null, bool includeBlank = false)
    {
        var data = await _outletService.GetAllAsync();

        var list = data.Items.Select(x => new SelectListItem
        {
            Text = x.Name,
            Value = x.OutletId.ToString(),
            Selected = selectedId.HasValue && x.OutletId == selectedId
        }).ToList();

        if (includeBlank)
        {
            list.Insert(0, new SelectListItem
            {
                Text = "-- Select Outlet --",
                Value = "",
                Selected = !selectedId.HasValue
            });
        }

        return new SelectList(list, "Value", "Text", selectedId);
    }


    // TABLE DROPDOWN
    public async Task<SelectList> GetTablesDropdownAsync(int? selectedId = null, bool includeBlank = false, bool isUpdate = false)
    {
        IEnumerable<TableDto> filterData = new List<TableDto>();

        var data = await _tableService.GetAllAsync();

        if (isUpdate)
        {
            filterData = data.Items.Where(x => x.TableId== selectedId && x.DeletedDate is null || x.IsOccupied==false);
        }
        else
        {
            filterData = data.Items.Where(x => x.IsOccupied == false);
        }


        var list = filterData.Select(x => new SelectListItem
        {
            Text = x.Name,
            Value = x.TableId.ToString(),
            Selected = selectedId.HasValue && x.TableId == selectedId
        }).ToList();

        if (includeBlank)
        {
            list.Insert(0, new SelectListItem
            {
                Text = "-- Select Table --",
                Value = "",
                Selected = !selectedId.HasValue
            });
        }

        return new SelectList(list, "Value", "Text", selectedId);
    }


    // PAYMENTOPTIONS DROPDOWN
    public async Task<SelectList> GetPaymentOptionsDropdownAsync(int? selectedId = null, bool includeBlank = false)
    {
        var data = await _paymentOptionsService.GetAllAsync();
        var filterData = data.Items.Where(x => x.DeletedDate == null);

        var list = filterData.Select(x => new SelectListItem
        {
            Text = x.Name,
            Value = x.PaymentOptionsId.ToString(),
            Selected = selectedId.HasValue && x.PaymentOptionsId == selectedId
        }).ToList();

        if (includeBlank)
        {
            list.Insert(0, new SelectListItem
            {
                Text = "-- Select Payment Option --",
                Value = "",
                Selected = !selectedId.HasValue
            });
        }

        return new SelectList(list, "Value", "Text", selectedId);
    }


    public async Task<SelectList> GetOrderTypeDropdownAsync(OrderType? selectedType = null,bool includeBlank = false)
    {
        var list = Enum.GetValues(typeof(OrderType))
            .Cast<OrderType>()
            .Select(x => new SelectListItem
            {
                Text = x.ToString(),   // You can customize later (see note below)
                Value = ((int)x).ToString(),
                Selected = selectedType.HasValue && x == selectedType
            })
            .ToList();

        if (includeBlank)
        {
            list.Insert(0, new SelectListItem
            {
                Text = "-- Select Order Type --",
                Value = "",
                Selected = !selectedType.HasValue
            });
        }

        return new SelectList(list, "Value", "Text", selectedType);
    }

    public async Task<SelectList> GetRoleDropdownAsync(Guid? selectedId = null, bool includeBlank = false)
    {
        var data = await _roleService.GetRoleDropdownAsync(selectedId, includeBlank);
        var filterData = data.Cast<SelectListItem>().ToList();

        if (selectedId.HasValue)
        {
            foreach (var item in filterData)
            {
                item.Selected = item.Value == selectedId.ToString();
            }
        }

 
        return new SelectList(filterData, "Value", "Text", selectedId?.ToString());
    }

    // EPAY DROPDOWN
    public async Task<SelectList> GetEpayDropdownAsync(int? selectedId = null, bool includeBlank = false)
    {
        var data = await _payService.GetAllAsync();

        var list = data.Items.Select(x => new SelectListItem
        {
            Text = x.Name,
            Value = x.EpayId.ToString(),
            Selected = selectedId.HasValue && x.EpayId == selectedId
        }).ToList();

        if (includeBlank)
        {
            list.Insert(0, new SelectListItem
            {
                Text = "-- Select Epay --",
                Value = "",
                Selected = !selectedId.HasValue
            });
        }

        return new SelectList(list, "Value", "Text", selectedId);
    }


    // SUPPLIER DROPDOWN
    public async Task<SelectList> GetSupplierDropdownAsync(int? selectedId = null, bool includeBlank = false)
    {
        var data = await _supplierService.GetAllAsync();

        var list = data.Items.Select(x => new SelectListItem
        {
            Text = x.SupplierName,
            Value = x.SupplierId.ToString(),
            Selected = selectedId.HasValue && x.SupplierId == selectedId
        }).ToList();

        if (includeBlank)
        {
            list.Insert(0, new SelectListItem
            {
                Text = "-- Select Supplier --",
                Value = "",
                Selected = !selectedId.HasValue
            });
        }

        return new SelectList(list, "Value", "Text", selectedId);
    }



    // BANK DROPDOWN
    public async Task<SelectList> GetBankDropdownAsync(int? selectedId = null, bool includeBlank = false)
    {
        var data = await _bankService.GetAllAsync();

        var list = data.Items.Select(x => new SelectListItem
        {
            Text = x.BankName,
            Value = x.BankId.ToString(),
            Selected = selectedId.HasValue && x.BankId == selectedId
        }).ToList();

        if (includeBlank)
        {
            list.Insert(0, new SelectListItem
            {
                Text = "-- Select Bank --",
                Value = "",
                Selected = !selectedId.HasValue
            });
        }

        return new SelectList(list, "Value", "Text", selectedId);
    }


    // DEBTOR DROPDOWN
    public async Task<SelectList> GetDebtorDropdownAsync(int? selectedId = null, bool includeBlank = false)
    {
        var data = await _debtorService.GetAllAsync();

        var list = data.Items.Select(x => new SelectListItem
        {
            Text = x.Name,
            Value = x.DebtorId.ToString(),
            Selected = selectedId.HasValue && x.DebtorId == selectedId
        }).ToList();

        if (includeBlank)
        {
            list.Insert(0, new SelectListItem
            {
                Text = "-- Select Debtor --",
                Value = "",
                Selected = !selectedId.HasValue
            });
        }

        return new SelectList(list, "Value", "Text", selectedId);
    }


    // STAFF/MEMBER DROPDOWN
    public async Task<SelectList> GetStaffDropdownAsync(int? selectedId = null, bool includeBlank = false)
    {
        var data = await _staffService.GetAllAsync();

        var list = data.Items.Select(x => new SelectListItem
        {
            Text = x.FirstName+" "+ x.LastName,
            Value = x.IdentityUserId.ToString(),
            Selected = selectedId.HasValue && x.StaffId == selectedId
        }).ToList();

        if (includeBlank)
        {
            list.Insert(0, new SelectListItem
            {
                Text = "-- Select Member --",
                Value = "",
                Selected = !selectedId.HasValue
            });
        }

        return new SelectList(list, "Value", "Text", selectedId);
    }




    // MENU DROPDOWN
    public async Task<SelectList> GetMenuDropdownAsync(int? selectedId = null, bool includeBlank = false)
    {
        var data = await _menuService.GetAllAsync();

        var list = data.Items.Select(x => new SelectListItem
        {
            Text = x.Name,
            Value = x.MenuId.ToString(),
            Selected = selectedId.HasValue && x.MenuId == selectedId
        }).ToList();

        if (includeBlank)
        {
            list.Insert(0, new SelectListItem
            {
                Text = "-- Select Menu --",
                Value = "",
                Selected = !selectedId.HasValue
            });
        }

        return new SelectList(list, "Value", "Text", selectedId);
    }


}