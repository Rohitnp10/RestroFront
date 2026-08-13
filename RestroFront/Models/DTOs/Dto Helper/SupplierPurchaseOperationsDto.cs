
public class SupplierPurchaseOperationsDto
{
    public IEnumerable<SupplierPurchaseDto> SupplierPurchaseDtos { get; set; } = new List<SupplierPurchaseDto>();
    public SupplierPurchaseDto? SupplierPurchaseDto { get; set; }
}
