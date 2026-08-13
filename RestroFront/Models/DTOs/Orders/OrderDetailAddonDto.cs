

public class OrderDetailAddonDto
{
    public int OrderDetailAddonId { get; set; }
    public int OrderDetailId { get; set; }
    public int MenuAddonId { get; set; }
    public decimal AddonPrice { get; set; }

    public string? MenuAddonName { get; set; }
    public int? OrdersDetailId { get; set; }

    //Base Entity Properties
    public int BranchId { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public DateTime? DeletedDate { get; set; }
    public string? ModifiedBy { get; set; }
    public string? DeleteBy { get; set; }
}
