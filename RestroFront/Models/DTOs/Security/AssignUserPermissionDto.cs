using System;
using System.Collections.Generic;
using System.Text;


public class AssignUserPermissionDto
{
    public string UserId { get; set; }
    public List<UserPermissionItemDto> Overrides { get; set; } = new();
}