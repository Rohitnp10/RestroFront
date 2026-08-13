using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

public class BillPrintHistoryDto 
{
    [Key]
    public int BillPrintHistoryId { get; set; }

    [Required]
    public int BillId { get; set; }
    /// <summary>
    /// 1 = Original, 2 = First Copy, 3 = Second Copy, ...
    /// </summary>
    [Required]
    public int PrintNo { get; set; }

    [Required]
    public BillPrintType PrintType { get; set; }

    [MaxLength(500)]
    public string? Reason { get; set; }

    [MaxLength(100)]
    public string? DeviceName { get; set; }

    [MaxLength(50)]
    public string? IPAddress { get; set; }

    //BaseEntityProp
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