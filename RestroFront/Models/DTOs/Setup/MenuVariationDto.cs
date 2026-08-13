
public class MenuVariationDto
{
    public int MenuVariationId { get; set; }
    public int? MenuId { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; } = 0;
    public bool IsDefault { get; set; }

    //Baseentity properties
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
