namespace RestroFront.Interfaces.FilterOrder;

public interface IOrderFilterService
{
    public Task<List<OrdersFilterDto>> GetOrderFilter(DateTime? FromDate, DateTime? ToDate,
 int? BranchId, string? SearchFilter,
int? Status, int? orderType);
}
