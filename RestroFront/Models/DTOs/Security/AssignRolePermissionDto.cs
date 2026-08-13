namespace RestroFront.Models.DTOs.Security;

// Application/DTOs/Auth/AssignRolePermissionDto.cs
public class AssignRolePermissionDto
{
    public int RoleId { get; set; }
    public List<int> PermissionIds { get; set; } = new(); // every checked box's PermissionId
}
