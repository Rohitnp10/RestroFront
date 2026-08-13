using Microsoft.AspNetCore.Identity;
using RestaurantManagementSystem.Web.Services.Implementations;
using RestaurantManagementSystem.Web.Services.Interfaces;
using RestaurantManagementSystem.Web.Services.MenuImport;
using RestroFront.Helpers;
using RestroFront.Interfaces;
using RestroFront.Interfaces.Dashboard;
using RestroFront.Interfaces.FilterOrder;
using RestroFront.Interfaces.Setup;
using RestroFront.Services;
using RestroFront.Services.OrderFilter;
using RestroFront.Services.Dashboard;
using RestroFront.Interfaces.YearClose;
using RestroFront.Services.YearClose;
using RestroFront.Interfaces.Bill;

namespace RestroFront.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        //services.AddScoped<IApiClient, ApiClient>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IMenuHeaderService, MenuHeaderService>();
        services.AddScoped<IMenuService, MenuService>();
        services.AddScoped<IOutletService, OutletService>();
        services.AddScoped<ICompanyService, CompanyService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IOrderDetailService, OrderDetailService>();
        services.AddScoped<ITokenTypeService, TokenTypeService>();
        services.AddScoped<ITableService, TableService>();
        services.AddScoped<ISystemMenuService, SystemMenuService>();
        services.AddScoped<ISystemSubMenuService, SystemSubMenuService>();
        services.AddScoped<IProductionTicketService, ProductionTicketService>(); //TokenTicketService
        services.AddScoped<IPaymentOptionsService, PaymentOptionservice>();
        services.AddScoped<IMenuAddonService, MenuAddonService>();
        services.AddScoped<IMenuAddonChoicesService, MenuAddonChoicesService>();
        services.AddScoped<IDebtorService, DebtorService>();
        services.AddScoped<IMenuVariationService, MenuVariationService>();
        services.AddScoped<IMenuAddonMappingService, MenuAddonMappingService>();
        services.AddScoped<IMenuToppingService, MenuToppingService>();
        services.AddScoped<IMenuToppingMappingService, MenuToppingMappingService>();
        services.AddScoped<IBillService, BillService>();
        services.AddScoped<INumberSequenceService, NumberSequenceService>();
        services.AddScoped<IOrderReturnService, OrderReturnService>();
        services.AddScoped<IStaffService, StaffService>();
        services.AddScoped<IBillDetailPrintService, BillDetailPrintService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<ISalesReportService, SalesReportService>();
        services.AddScoped<IBillInfoService, BillInfoService>();
        services.AddScoped<IMenuPdfService, MenuPdfService>();
        services.AddScoped<IMenuImportService, MenuImportService>();
        services.AddScoped<IEpayService, EpayService>();
        services.AddScoped<IOrderFilterService, OrderFilterService>();

        services.AddScoped<IDailySalesReportService, DailySalesReportService>();
        services.AddScoped<IItemCancellationReportService, ItemCancellationReportService>();
        services.AddScoped<IItemSaleSummaryReportService, ItemSaleSummaryReportService>();
        services.AddScoped<ISalesDetailReportService, SalesDetailReportService>();
        services.AddScoped<ISalesRegisterReportService, SalesRegisterReportService>();
        services.AddScoped<ISalesSummaryReportService, SalesSummaryReportService>();
        services.AddScoped<IPosCardService, PosCardService>();
        services.AddScoped<IAdvanceReceiptService, AdvanceReceiptService>();
        services.AddScoped<IReceivableReceiptService, ReceivableReceiptService>();
        services.AddScoped<ISalesReturnService, SalesReturnService>();
        services.AddScoped<ISalesReturnDetailService, SalesReturnDetailService>();
        services.AddScoped<ICashierDaySummaryReportService, CashierDaySummaryReportService>();
        services.AddScoped<IBillPrintHistoryService, BillPrintHistoryService>();
        services.AddScoped<IIRDTransactionRegisterReportService, IRDTransactionRegisterReportService>();
        services.AddScoped<IDateConversionService, DateConversionService>();
        services.AddScoped<ISettingService, SettingService>();
        services.AddScoped<IOpeningBalanceService, OpeningBalanceService>();
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<IExpenseService, ExpenseService>();
        services.AddScoped<IPurchaseExpenseService, PurchaseExpenseService>();
        services.AddScoped<ISupplierPurchaseService, SupplierPurchaseService>();
        services.AddScoped<IDayBooksReportService, DayBooksReportService>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IUserPermissionService, UserPermissionService>();
        services.AddScoped<IRolePermissionService, RolePermissionService>();
        services.AddScoped<IExcelExportService, ExcelExportService>();
        services.AddScoped<IBankService, BankService>();
        services.AddScoped<IBankInOutService, BankInOutService>();
        services.AddScoped<ICashInOutService, CashInOutService>();
        services.AddScoped<IBankReportService, BankReportService>();
        services.AddScoped<IPrinterService, PrinterService>();
        services.AddScoped<IPrintJobService, PrintJobService>();
        services.AddScoped<IDashboardApiService, DashboardApiService>();
        services.AddScoped<IFiscalYearService, FiscalYearService>();
        services.AddScoped<IBillPreviewService, BillPreviewService>();



        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<OrderMappingProfile>();
        });
        //Pdf Print
        services.AddScoped<IPdfService, PdfService>();
        services.AddScoped<IRazorViewToStringRenderer, RazorViewToStringRenderer>();

        services.AddScoped<MVCDropdownHelper>();
        services.AddScoped<LicenseService>();

        return services;
    }
}