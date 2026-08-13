public class SupplierOperationsDto
{
    public IEnumerable<SupplierDto> SupplierDtos { get; set; } = new List<SupplierDto>();
    public SupplierDto? SupplierDto { get; set; }
}
