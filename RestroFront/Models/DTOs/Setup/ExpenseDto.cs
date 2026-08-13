using System;
using System.Collections.Generic;
using System.Text;


public class ExpenseDto
{
    public int ExpenseId { get; set; }

    public DateTime ExpenseDate { get; set; } = DateTime.Today;

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Amount { get; set; }

    public string? ExpenseCategory { get; set; }

    public string PaymentMethod { get; set; } = string.Empty;
    public string? ReferenceNumber { get; set; }

    public string? AttachmentPath { get; set; }

    public bool IsPaid { get; set; } = true;

    public bool IsActive { get; set; } = true;
    public string? ExpenseNumber { get; set; } = string.Empty;
    public string? NepaliDate { get; set; }
    public string? FiscalYear { get; set; }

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