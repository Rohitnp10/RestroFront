

public class StaffDto
{
    public int StaffId { get; set; }

    public string? IdentityUserId { get; set; }

    public string? StaffCode { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public string ContactNumber { get; set; }
    public string? AlternateContactNumber { get; set; }

    public string EmailAddress { get; set; }

    public string? Address { get; set; }

    public DateTime? DateOfBirth { get; set; }

    public DateTime? JoiningDate { get; set; }

    public DateTime? ResignationDate { get; set; }

    public string Designation { get; set; }

    public decimal Salary { get; set; } = 0m;

    public string? EmergencyContactName { get; set; }

    public string? EmergencyContactNumber { get; set; }
    public bool IsActive { get; set; } = true;
    //public virtual ApplicationUser? User { get; set; }

    //Base Props

    public int BranchId { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public DateTime? DeletedDate { get; set; }
    public string? ModifiedBy { get; set; }
    public string? DeleteBy { get; set; }


    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;

    public string? UserId { get; set; }
    public string? Mode { get; set; }
}
