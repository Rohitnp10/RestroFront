using RestroFront.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


public class OrdersDetailDto
{
    public int OrdersDetailId { get; set; }


    public int OrdersId { get; set; }

    public int MenuId { get; set; }

    [Required(ErrorMessage = "Quantity is required.")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Unit price is required.")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }

    [Required(ErrorMessage = "OrdersAmount is required.")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal OrdersNetAmount { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal OrdersNetAmountIncTax { get; set; }
    public decimal OrdersDiscountAmount { get; set; }
    [Column(TypeName = "decimal(10,2)")]
    public decimal OrdersDiscountPercentage { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal OrdersTaxAmount { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal OrdersTotalAmount { get; set; }
    public string? ModifiedBy { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime? DateDeleted { get; set; }
    public DateTime? DateModified { get; set; }
    public string? OrderDetailTokenNo { get; set; }
    public string? Remarks { get; set; }
    public string? CancellationRemarks { get; set; }
    public bool IsFree { get; set; } = false;
    public bool IsTakeAway { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public bool IsSplit { get; set; } = false;
    public int? IsSplitOrderId { get; set; }
    public int? TokenTypeId { get; set; }

    public int? MenuVariationId { get; set; }
    public decimal VariationPrice { get; set; }
    public string? MenuName { get; set; }
    public string? StatusName { get; set; }
    public int? IsComplimentary { get; set; }
    public OrderStatus Status { get; set; }
    public string? TokenNo { get; set; }
    public int? ReturnQuantity { get; set; }
    public ICollection<OrderDetailAddonDto> Addons { get; set; } = new List<OrderDetailAddonDto>();
    public ICollection<OrderDetailToppingDto> Toppings { get; set; } = new List<OrderDetailToppingDto>();
}
