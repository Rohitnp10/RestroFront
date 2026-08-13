
using RestroFront.Models.Enums;

public class OrderListDto
{
    public int OrdersId { get; set; }
    public string OrderNo { get; set; }
    public string CustomerName { get; set; }
    public string OrderType { get; set; }
    public int OrderStatus { get; set; }
    public string TableName { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime OrderDate { get; set; }
    public int TotalItems { get; set; }

    public int ProcessingItems { get; set; }
    public int ServedItems { get; set; }
    public int CancelledItems { get; set; }
    public int ComplimentaryItems { get; set; }

}

public class OrderListResponseDto
{
    public List<OrderListDto> Orders { get; set; } = new List<OrderListDto>();
    public OrderListDto Order { get; set; }
    public OrdersDto OrderCalculation { get; set; } //Inital Order Model to Display
    public List<OrderDetailResponseDto> OrdersDetail { get; set; }
    public IEnumerable<PaymentOptionsDto>? PaymentOptionsDto { get; set; } = new List<PaymentOptionsDto>();
    public ModifyOrderDto ModifyOrderDto { get; set; }

}

public class OrderandOrderDetailResponseDto
{
    public OrdersDto? OrderCalculation { get; set; } //Inital Order Model to Display
    public List<OrderDetailResponseDto>? OrdersDetail { get; set; }
    public ModifyOrderDto ModifyOrderDto { get; set; }


}


public class OrderDetailResponseDto
{
    public int OrdersDetailId { get; set; }
    public int MenuId { get; set; }
    public string MenuName { get; set; }
    public OrderStatus Status { get; set; }
    public int Quantity { get; set; }
    public decimal OrdersTotalAmount { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal OrdersNetAmount { get; set; }
}
