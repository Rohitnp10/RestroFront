using System;
using System.Collections.Generic;
using System.Text;

public class SupplierPurchaseDto
{
    public int SupplierPurchaseId { get; set; }

    public string? PurchaseNumber { get; set; } = string.Empty;

    public DateTime PurchaseDate { get; set; }

    public int SupplierId { get; set; }
    public int? Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string? InvoiceNumber { get; set; }

    public string? Description { get; set; }

    public decimal SubTotal { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal PaidAmount { get; set; }

    public decimal DueAmount { get; set; }

    public string PaymentMethod { get; set; } = string.Empty;

    public string? Status { get; set; }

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
