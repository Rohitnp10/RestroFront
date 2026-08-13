using RestroFront.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


public class OrdersDto
{
    public int OrdersId { get; set; }

    [Required(ErrorMessage = "Orders date is required.")]
    public DateTime OrdersDate { get; set; } = DateTime.Now;
    public int TableId { get; set; }
    public OrderStatus Status { get; set; }
    public OrderType OrderType { get; set; }

    [MaxLength(250)]
    public string? Notes { get; set; }
    public string OrderNo { get; set; }

    [Required(ErrorMessage = "OrdersAmount is required.")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal OrdersNetAmount { get; set; } //SubTotal

    [Column(TypeName = "decimal(10,2)")]
    public decimal OrdersNetAmountIncTax { get; set; }
    [Column(TypeName = "decimal(10,2)")]
    public decimal OrdersDiscountAmount { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal OrdersDiscountPercentage { get; set; }
    [Column(TypeName = "decimal(10,2)")]
    public decimal OrdersTaxAmount { get; set; }
    [Column(TypeName = "decimal(10,2)")]
    public decimal OrdersTotalAmount { get; set; }
    public string? CustomerName { get; set; }
    public string? Address { get; set; }
    public string? CardNo { get; set; }
    public int? Pax { get; set; }
    public string? ContactNo { get; set; }
    public string? DiscountReason { get; set; }
    public string? PanNo { get; set; }
    public string? ReservationNo { get; set; }
    public bool isSplitOrder { get; set; } = false;
    public bool isMergeOrder { get; set; } = false;
    public int? MergedParentOrderId { get; set; }
    public int? SplitParentOrderId { get; set; }
    public string? NepaliDate { get; set; }
    public string? FiscalYear { get; set; }
    public ICollection<OrdersDetailDto> OrdersDetails { get; set; } = new List<OrdersDetailDto>();

    public string? UserId { get; set; }
    public string? Mode { get; set; }
}
