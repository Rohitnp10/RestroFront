public class OrderDetailVariationDto
{
    public int OrderDetailVariationId { get; set; }

    public int OrderDetailId { get; set; }

    public int MenuVariationId { get; set; }

    public decimal VariationPrice { get; set; }

    public string? MenuVariationName { get; set; }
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
