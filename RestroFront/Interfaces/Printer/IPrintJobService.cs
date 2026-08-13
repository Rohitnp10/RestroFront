using RestaurantManagementSystem.Application.DTOs.Printer;

public interface IPrintJobService
{
    Task<List<PrintJobDto>> GetByOrderAsync(int orderId);
    Task<long> ReprintAsync(long printJobId);
    Task<List<long>> ReprintOrderAsync(int orderId);
    Task<List<long>> PrintBillAsync(int billId, int orderId, int outletId);
}