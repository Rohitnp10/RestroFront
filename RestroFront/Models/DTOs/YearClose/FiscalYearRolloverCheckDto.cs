namespace RestroFront.Models.DTOs.YearClose;

public class FiscalYearRolloverCheckDto
{
    public bool NeedsRollover { get; set; }
    public string? ExistingFiscalYear { get; set; }
    public string? NewFiscalYear { get; set; }
}