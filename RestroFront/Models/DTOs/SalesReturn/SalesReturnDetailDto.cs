using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace RestaurantManagementSystem.Domain.Entities.SalesReturn;

public class SalesReturnDetailDto
{
    [Key]
    public int SalesReturnDetailId { get; set; }
    public int SalesReturnId { get; set; }
    public int OrdersDetailId { get; set; }
    public int MenuId { get; set; }
    public int ReturnQuantity { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal ReturnDetailAmount { get; set; }


    //BaseEntity Properties
    public int BranchId { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public DateTime? DeletedDate { get; set; }
    public string? ModifiedBy { get; set; }
    public string? DeleteBy { get; set; }

}
