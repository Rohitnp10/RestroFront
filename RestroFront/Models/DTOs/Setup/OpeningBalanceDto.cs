using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

public class OpeningBalanceDto
{
    [Key]
    public int OpeningBalanceId { get; set; }

    public DateTime OpeningDate { get; set; }

    public decimal Amount { get; set; }
    public string? NepaliDate { get; set; }
    public string? FiscalYear { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    //BaseEntity Props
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