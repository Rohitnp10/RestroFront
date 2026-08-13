using System;
using System.Collections.Generic;
using System.Text;


public class UserPermissionAssignmentResultDto
{
    public List<int> RoleDefaultIds { get; set; } = new();
    public List<UserPermissionItemDto> Overrides { get; set; } = new();
}