public class BillResponseDto
{
    public int BillId { get; set; }

    public string BillNo { get; set; } = string.Empty;

    public bool IrdSyncSuccess { get; set; }

    public string IrdSyncMessage { get; set; } = string.Empty;
}