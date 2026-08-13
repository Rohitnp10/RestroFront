
public class MenuAddonDto
{
    public int MenuAddonId { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int? SortOrder { get; set; }

    public int? MenuId { get; set; }
    public int? MenuAddonMappingId { get; set; }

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
