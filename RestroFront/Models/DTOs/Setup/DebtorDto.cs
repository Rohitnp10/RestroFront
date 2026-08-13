
public class DebtorDto
{
    public int DebtorId { get; set; }
    public string Name { get; set; }
    public string ContactNumber { get; set; } 
    public string? BackupContactNumber { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public DateTime? DateofBirth { get; set; }
    public DateTime? AnniversaryDate { get; set; }
    public decimal? PerviousCreditAmount { get; set; } = 0m;
    public bool AllowCredit { get; set; } = true;
    public string? PanNumber { get; set; }
    public decimal? DefaultDiscountPercentage { get; set; } = 0m;
    public decimal? MaxCreditAllowed { get; set; } = 0m;
    public string? Attachments { get; set; }
    public DebtorType Type { get; set; }

    //BaseEntity Properties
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
