using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;


public class ReceivableReceiptDto 
{
    [Key]
    public int ReceivableReceiptId { get; set; }

    [Required]
    public string ReceiptNo { get; set; } = string.Empty;

    public DateTime ReceiptDate { get; set; }

    public int DebtorId { get; set; }

    // Total of receipt details
    public decimal TotalAmount { get; set; }

    public string? ReferenceNo { get; set; }

    public string? Remarks { get; set; }
    public string? NepaliDate { get; set; }
    public string? FiscalYear { get; set; }
    public ICollection<ReceivableReceiptDetailDto> ReceiptDetails { get; set; } = new List<ReceivableReceiptDetailDto>();

    public string? UserId { get; set; }
    public string? Mode { get; set; }

}

