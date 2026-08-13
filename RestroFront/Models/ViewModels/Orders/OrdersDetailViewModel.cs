using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestroFront.Models.ViewModels.Orders;

public class OrdersDetailViewModel
{
    public int OrdersDetailId { get; set; }

    [ForeignKey(nameof(Orders))]
    public int OrdersId { get; set; }
    public int MenuId { get; set; }

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(1, 100, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Unit price is required.")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }

    [Required(ErrorMessage = "OrdersAmount is required.")]
    [Column(TypeName = "decimal(10,2)")]
    [Range(0.01, 10000, ErrorMessage = "OrdersAmount must be greater than 0.")]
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
    public bool IsFree { get; set; } = false;
    public bool IsTakeAway { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public bool IsSplit { get; set; } = false;
    public int? IsSplitOrderId { get; set; }

    public int TotalItems { get; set; }
    public int ProcessingItems { get; set; }
    public int ServedItems { get; set; }
    public int CancelledItems { get; set; }
    public int ComplimentaryItems { get; set; }
}
