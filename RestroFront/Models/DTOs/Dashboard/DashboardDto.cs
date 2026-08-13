using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagementSystem.Application.DTOs.Dashboard;

public class DashboardViewModel
{
    public DashboardStatCardsDto? StatCards { get; set; }
    public List<MonthlySalesTrendDto> MonthlySalesTrend { get; set; } = new();
    public List<TopSellingItemDto> TopSellingItems { get; set; } = new();
    public List<SalesByPaymentMethodDto> SalesByPaymentMethod { get; set; } = new();
    public List<SalesByCategoryDto> SalesByCategory { get; set; } = new();
    public List<CashCreditTotalDto> CashCreditTotal { get; set; } = new();
    public CurrentOrderandTableSummary CurrentOrderandTableSummary { get; set; } = new();
    public int StaffCount { get; set; }
}

public class DashboardStatCardsDto
{
    public decimal TotalSales { get; set; }
    public int OrderCount { get; set; }
    public decimal AvgOrderValue { get; set; }
    public decimal? SalesTrendPct { get; set; }
    public decimal? OrdersTrendPct { get; set; }
    public decimal CreditReceivable { get; set; }
    public int DebtorCount { get; set; }

    public decimal CashTotal { get; set; }
    public decimal CreditTotal { get; set; }
    public decimal GrandTotal { get; set; }
}

public class MonthlySalesTrendDto
{
    public int MonthNo { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public decimal TotalSales { get; set; }
    public int OrderCount { get; set; }
}

public class TopSellingItemDto
{
    public int MenuId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public decimal TotalQuantitySold { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class SalesByPaymentMethodDto
{
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
}

public class SalesByCategoryDto
{
    public int MenuHeaderId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal TotalRevenue { get; set; }
}

public class CashCreditTotalDto
{
    public decimal CashTotal { get; set; }
    public decimal CreditTotal { get; set; }
    public decimal GrandTotal { get; set; }

}

public class CurrentOrderandTableSummary
{
    public int RunningTablesCount { get; set; }
    public decimal RunningTablesAmount { get; set; }
    public int RunningTablesPax { get; set; }
    public int OpenTablesCount { get; set; }
    public int ServedItemsCount { get; set; }
    public int CancelledItemsCount { get; set; }
    public int ComplimentaryItemsCount { get; set; }
}