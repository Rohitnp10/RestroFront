using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;

public class AdvanceReceiptDetailDto 
{
    [Key]
    public int AdvanceReceiptDetailId { get; set; }

    public int AdvanceReceiptId { get; set; }

    public int PaymentOptionsId { get; set; }

    public int? EPayId { get; set; }
    public int? PosCardId { get; set; }

    public decimal Amount { get; set; }

    public string? PaymentName { get; set; }

    //public virtual AdvanceReceiptDto AdvanceReceipt { get; set; }

    //BaseEntity Prop
    public int BranchId { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public DateTime? DeletedDate { get; set; }
    public string? ModifiedBy { get; set; }
    public string? DeleteBy { get; set; }
}