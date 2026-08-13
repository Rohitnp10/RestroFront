using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestroFront.Models.DTOs.Bill;

public class BillDto
{
    public int BillId { get; set; }

    [ForeignKey("OrdersId")]
    public int OrdersId { get; set; }
    public string BillNo { get; set; } = null!;
    public string? BillAlias { get; set; } = null!;

    [Required(ErrorMessage = "Invoice date is required.")]
    public DateTime BillDate { get; set; } = DateTime.Now;
    public decimal SubTotalAmount { get; set; }
    public decimal DiscountAmount { get; set; } = 0;
    public decimal TaxableAmount { get; set; }
    public decimal VatAmount { get; set; } = 0;

    [Required(ErrorMessage = "Bill TotalAmount is required.")]
    public decimal TotalAmount { get; set; }
    public string? Remarks { get; set; }
    public decimal? DiscountPercentage { get; set; }

    [Required(ErrorMessage = "Invoice date is required.")]
    public string? NepaliDate { get; set; }
    public string? FiscalYear { get; set; }
    public DateTime PrintedTime { get; set; } = DateTime.Today;
    public string PrintedBy { get; set; } = string.Empty;
    public bool IsPrinted { get; set; } = false;
    public bool IsRealtime { get; set; } = false;
    public decimal? VAT_Refund_Amount { get; set; } = 0;
    public string? Transaction_Id { get; set; }
    public bool isIrdSync { get; set; }
    public OrdersDto? Orders { get; set; }
    public ICollection<BillDetailDto> BillDetails { get; set; } = new List<BillDetailDto>();

    public string? CustomerName { get; set; }
    public string? Address { get; set; }
    public string? ContactNo { get; set; }
    public string? PanNo { get; set; }


    //BaseEntity Properties
    public int BranchId { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public DateTime? DeletedDate { get; set; }
    public string? ModifiedBy { get; set; }
    public string? DeleteBy { get; set; }

    public string? UserId { get; set; }
    public string? Mode { get; set; }
}
