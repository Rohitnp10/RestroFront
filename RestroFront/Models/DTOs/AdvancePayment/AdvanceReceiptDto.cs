using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class AdvanceReceiptDto
{
    [Key]
    public int AdvanceReceiptId { get; set; }

    [Required]
    public string ReceiptNo { get; set; } = string.Empty;

    public DateTime ReceiptDate { get; set; }

    public int DebtorId { get; set; }

    public decimal TotalAmount { get; set; }

    public string? ReferenceNo { get; set; }

    public string? Remarks { get; set; }
    public string? NepaliDate { get; set; }
    public string? FiscalYear { get; set; }

    public ICollection<AdvanceReceiptDetailDto> ReceiptDetails { get; set; }
        = new List<AdvanceReceiptDetailDto>();

    //BaseEntity Prop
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