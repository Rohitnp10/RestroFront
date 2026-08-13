namespace RestroFront.Models.DTOs.Setup;

public class SettingDto
{
    public int SettingId { get; set; }
    public string Key { get; set; } = null!;
    public string Value { get; set; } = null!;
    public string Description { get; set; } = null!;

    //BaseEntity properties
    public int BranchId { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public DateTime? DeletedDate { get; set; }
    public string? ModifiedBy { get; set; }
    public string? DeleteBy { get; set; }
    public string? UserId { get; set; }
    public string? Mode { get; set; }
}


public class UpdateSettingRequestDto
{
    public int SettingId { get; set; }
    public string Value { get; set; } = string.Empty;
}