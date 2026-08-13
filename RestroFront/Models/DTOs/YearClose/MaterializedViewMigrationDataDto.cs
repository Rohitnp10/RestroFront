namespace RestaurantManagementSystem.Application.DTOs.MaterializedViewMigrationData;

public class MaterializedViewMigrationDataDto
{
    public long MaterializedViewMigrationDataId { get; set; }
    public long BillId { get; set; }
    public int BranchId { get; set; }
    public string? UserId { get; set; }
    public string FiscalYear { get; set; } = string.Empty;
    public string BillNo { get; set; } = string.Empty;
    public string? CustomerName { get; set; }
    public string? PanNo { get; set; }
    public DateTime BillDate { get; set; }
    public decimal SubTotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxableAmount { get; set; }
    public decimal VatAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal VAT_Refund_Amount { get; set; }
    public string? PaymentName { get; set; }
    public string? Transaction_Id { get; set; }
    public bool IsRealtime { get; set; }
    public bool IsPrinted { get; set; }
    public bool IsIrdSync { get; set; }
    public DateTime? PrintedTime { get; set; }
    public string? CreatedBy { get; set; }
    public string? PrintedBy { get; set; }
    public DateTime CreatedDate { get; set; }
}