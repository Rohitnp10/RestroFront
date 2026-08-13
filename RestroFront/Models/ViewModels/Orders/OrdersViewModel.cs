using RestroFront.Models.DTOs.Setup;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RestroFront.Models.Enums;
using RestroFront.Models.ViewModels.Orders;

public class OrderViewModel
{
    public int OrdersId { get; set; }

    [Required(ErrorMessage = "Orders date is required.")]
    public DateTime OrdersDate { get; set; } = DateTime.Now;

    public int OutletId { get; set; }
    public OrderStatus Status { get; set; }

    [MaxLength(250)]
    public string? Notes { get; set; }
    public string OrderNo { get; set; }

    [Required(ErrorMessage = "OrdersAmount is required.")]
    [Column(TypeName = "decimal(10,2)")]
    [Range(0.01, 10000, ErrorMessage = "OrdersAmount must be greater than 0.")]
    public decimal OrdersNetAmount { get; set; }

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
    public ICollection<OrdersDetailViewModel> OrdersDetails { get; set; } = new List<OrdersDetailViewModel>();
}
