public interface IProductionTicketService
{
    Task<List<ProductionTicketDto>> BuildProductionTicketsAsync(
        ICollection<OrdersDetailDto> orderDetails);
}