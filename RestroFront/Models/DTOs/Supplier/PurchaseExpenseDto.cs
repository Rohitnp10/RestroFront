using System;
using System.Collections.Generic;
using System.Text;


public class PurchaseExpenseDto
{
    public int PurchaseExpenseId { get; set; }

    public string ExpenseNumber { get; set; } = string.Empty;

    public DateTime ExpenseDate { get; set; } = DateTime.Today;

    public int SupplierId { get; set; }

    public decimal Amount { get; set; }

    public string PaymentMethod { get; set; } = string.Empty;

    public string? ReferenceNumber { get; set; }

    public string? Description { get; set; }

    public string? AttachmentPath { get; set; }

    //BaseProperties
    public int BranchId { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public DateTime? DeletedDate { get; set; }
    public string? ModifiedBy { get; set; }
    public string? DeleteBy { get; set; }
    public string? Mode { get; set; } //Track the mode(mobile,web) api call made for post 
}
