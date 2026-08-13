using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;


public class ReceivableReceiptDetailDto
{
    [Key]
    public int ReceivableReceiptDetailId { get; set; }

    public int ReceivableReceiptId { get; set; }

    public int PaymentOptionsId { get; set; }
    public int? EPayId { get; set; }
    public int? PosCardId { get; set; }

    public decimal Amount { get; set; }
    public string? PaymentName { get; set; }
    //public virtual ReceivableReceiptDetailDto ReceivableReceipt { get; set; }

    //BaseEntity Properties
    public int BranchId { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public DateTime? DeletedDate { get; set; }
    public string? ModifiedBy { get; set; }
    public string? DeleteBy { get; set; }
}