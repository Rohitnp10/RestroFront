
using RestaurantManagementSystem.Domain.Entities.SalesReturn;

public class ModifyOrderDto
{
    public OrdersDto Order { get; set; }

    public List<OrdersDetailDto> OrderDetails { get; set; } = [];

    public List<OrderDetailVariationDto> Variations { get; set; } = [];

    public List<OrderDetailAddonDto> Addons { get; set; } = [];

    public List<OrderDetailToppingDto> Toppings { get; set; } = [];

    public SalesReturnDto SalesReturnDto { get; set; } = new();

    public List<SalesReturnDetailDto> SalesReturnDetailDto { get; set; } = [];

}
