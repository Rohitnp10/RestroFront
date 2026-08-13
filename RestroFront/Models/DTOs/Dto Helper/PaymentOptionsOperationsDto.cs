public class PaymentOptionsOperationsDto
{
    public IEnumerable<PaymentOptionsDto> PaymentOptionsDtos { get; set; } = new List<PaymentOptionsDto>();
    public PaymentOptionsDto? PaymentOptionsDto { get; set; }
}
