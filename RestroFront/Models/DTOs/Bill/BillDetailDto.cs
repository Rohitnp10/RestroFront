using System.ComponentModel.DataAnnotations.Schema;

namespace RestroFront.Models.DTOs.Bill;

public class BillDetailDto
{
    public int BillDetailId { get; set; }
    public decimal BillSummaryAmount { get; set; }
    public string? PaymentName { get; set; }
    public string? Remarks { get; set; }

    [ForeignKey("PaymentOptionsId")]
    public int PaymentOptionsId { get; set; }
    public PaymentOptionsDto? PaymentOptions { get; set; }

    public int? DebtorId { get; set; }
    public int? EpayId { get; set; }
    public int? PosCardId { get; set; }

    [ForeignKey("BillId")]
    public int BillId { get; set; }
    public BillDto? Bill { get; set; }
    public string? DebtorsName { get; set; }
    //public int? EpayId { get; set; }


    //BaseEntity Properties
    public int BranchId { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public DateTime? DeletedDate { get; set; }
    public string? ModifiedBy { get; set; }
    public string? DeleteBy { get; set; }
}
