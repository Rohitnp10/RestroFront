
public class PaymentOptionsDto
{
    public int PaymentOptionsId { get; set; }
    public string Name { get; set; }
    public string? Alias { get; set; }
    public string? Description { get; set; }

    //Baseentiies Properties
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
