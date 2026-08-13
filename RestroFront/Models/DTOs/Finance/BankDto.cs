using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

public class BankDto 
{
    [Key]
    public int BankId { get; set; }

    public string BankName { get; set; } = string.Empty;

    public string? ContactPerson { get; set; }

    public string? PanNumber { get; set; }

    public string? PhoneNumber { get; set; }

    public string? MobileNumber { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? Country { get; set; }

    public string? PostalCode { get; set; }

    public decimal OpeningBalance { get; set; }

    public string? Notes { get; set; }

    public string? Attachments { get; set; }
    public decimal? TotalBankIn { get; set; }
    public decimal? TotalBankOut { get; set; }
    public decimal? NetBalance { get; set; }
    public decimal? BalanceAmount { get; set; }
    public string? BalanceStatus { get; set; }



    //BaseEntity Prop   
    public int BranchId { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public DateTime? DeletedDate { get; set; }
    public string? ModifiedBy { get; set; }
    public string? DeleteBy { get; set; }
    public string? UserId { get; set; }
    public string? Mode { get; set; } //Track the mode(mobile,web) api call made for post 

}