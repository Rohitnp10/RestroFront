using RestaurantManagementSystem.Application.DTOs.Dashboard;

namespace RestroFront.Interfaces.Dashboard;

public interface IDashboardApiService
{
    Task<DashboardStatCardsDto?> GetStatCardsAsync(int? branchId, DateTime fromDate, DateTime toDate);
    Task<List<MonthlySalesTrendDto>> GetMonthlySalesTrendAsync(int? branchId, int year);
    Task<List<TopSellingItemDto>> GetTopSellingItemsAsync(int? branchId, DateTime fromDate, DateTime toDate, int topN = 5);
    Task<List<SalesByPaymentMethodDto>> GetSalesByPaymentMethodAsync(int? branchId, DateTime fromDate, DateTime toDate);
    Task<List<SalesByCategoryDto>> GetSalesByCategoryAsync(int? branchId, DateTime fromDate, DateTime toDate, int topN = 5);
    Task<List<CashCreditTotalDto>> GetCashCredtiTotalAsync(int? branchId, DateTime fromDate, DateTime toDate);
    Task<CurrentOrderandTableSummary> GetCurrentOrderandTableSummary(DateTime fromDate, DateTime toDate);
}