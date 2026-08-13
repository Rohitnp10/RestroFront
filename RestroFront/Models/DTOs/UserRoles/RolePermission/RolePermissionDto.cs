using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace RestaurantManagementSystem.Domain.Entities.UserRoles.RolePermission;

public class RolePermissionDto
{
    [Key]
    public int RolePermissionId { get; set; }
    public int RoleId { get; set; }
    public int PermissionId { get; set; }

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
