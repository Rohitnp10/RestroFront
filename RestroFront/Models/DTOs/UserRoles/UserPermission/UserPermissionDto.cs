using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;


public class UserPermissionDto
{
    [Key]
    public int UserPermissionId { get; set; }
    public string UserId { get; set; }
    public int PermissionId { get; set; }
    public int? StaffId { get; set; }
    public bool isAllowed { get; set; } = false;


    //BaseEntity properties
    public int BranchId { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public DateTime? DeletedDate { get; set; }
    public string? ModifiedBy { get; set; }
    public string? DeleteBy { get; set; }
    public string? Mode { get; set; } //Track the mode(mobile,web) api call made for post 
}
