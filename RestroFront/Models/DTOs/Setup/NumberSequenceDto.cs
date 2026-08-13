
public class NumberSequenceDto
{
    public int NumberSequenceId { get; set; }
    public SequenceType SequenceType { get; set; }
    // BILL
    // ORDER
    // KOT
    // BOT
    // COT
    public string Prefix { get; set; } = string.Empty;
    public long CurrentNumber { get; set; }
    public int PaddingLength { get; set; } = 5;
    // 00001
    public string? FiscalYear { get; set; }
    public bool IsActive { get; set; } = true;
}
