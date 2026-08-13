namespace RestaurantManagementSystem.Application.Features.License.Dtos;

public class LicenseValidationResultDto
{
    public bool IsValid { get; set; }
    public string? CompanyName { get; set; }
    public string? VATNo { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string Message { get; set; } = string.Empty;
}
