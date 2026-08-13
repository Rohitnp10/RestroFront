using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using RestaurantManagementSystem.Domain.Enums; 


public class BankInOutDto
{
    [Key]
    public int BankInOutId { get; set; }
    public BankInOutType BankInOutType { get; set; } //BankIn/BankOut Type
    public string SourceMode { get; set; } = null!; //Debtor/Agent/Supplier/Customer/Other
    public int? DebtorId { get; set; }
    public int? BankId { get; set; }
    public int? SupplierId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public string? Description { get; set; }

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
