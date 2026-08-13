using RestroFront.Models.DTOs.Setup;

namespace RestaurantManagementSystem.Web.Models.DTOs;

public class AuthResponseDto
{
    public string AccessToken { get; set; } = null!;
    public string RefreshToken { get; set; } = null!;
    public string SessionId { get; set; } = null!;
    public string UserId { get; set; } = null!;
    public string Role { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public int BranchId { get; set; }
    public List<SystemMenuDto> SystemMenus { get; set; } = new List<SystemMenuDto>();
    public List<string> Permissions { get; set; }
}