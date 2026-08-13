using System;
using System.Collections.Generic;
using System.Text;


public class SupplierDto
{
    public int SupplierId { get; set; }

    public string SupplierName { get; set; } = string.Empty;

    public string? ContactPerson { get; set; }

    public string? PanNumber { get; set; }

    public string PhoneNumber { get; set; }

    public string? MobileNumber { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? Country { get; set; }

    public string? PostalCode { get; set; }

    public decimal OpeningBalance { get; set; }
    public decimal? TotalPurchaseAmount { get; set; }
    public decimal? TotalExpensePaid { get; set; }
    public decimal? NetBalance { get; set; }
    public decimal? BalanceAmount { get; set; }

    public string? BalanceStatus { get; set; }
    public string? Notes { get; set; }

    public bool IsActive { get; set; } = true;

    public string? Attachments { get; set; }

    //BaseEntity properties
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
