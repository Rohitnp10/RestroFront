public class BillPrintInfoDto
{
    public int PrintNo { get; set; }

    public BillPrintType PrintType { get; set; }

    public string HeaderText { get; set; } = string.Empty;

    public DateTime PrintedOn { get; set; }

    public string PrintedBy { get; set; } = string.Empty;
}