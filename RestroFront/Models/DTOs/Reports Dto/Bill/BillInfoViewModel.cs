
using RestroFront.Models.DTOs.Bill;

public class BillInfoViewModel
{
    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public int? BillId { get; set; }
    public string? UserId { get; set; }
    public string? BillNo { get; set; }
    public int? IsIrdSync { get; set; }
    public List<BillDto> Bill { get; set; } = new List<BillDto>();

}
