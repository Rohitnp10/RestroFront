using System;

public class DebtorBalanceDto
{
    public int DebtorId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? ContactNumber { get; set; }
    public string? Address { get; set; }

    /// <summary>
    /// Previous/Open balance brought forward.
    /// </summary>
    public decimal OpeningCreditAmount { get; set; }

    /// <summary>
    /// Total credit sales (from BillDetail).
    /// </summary>
    public decimal TotalCreditGiven { get; set; }

    /// <summary>
    /// Total amount received as Advance Receipt.
    /// </summary>
    public decimal TotalAdvanceReceived { get; set; }

    /// <summary>
    /// Total amount received through Receivable Receipt.
    /// </summary>
    public decimal TotalReceivablePaid { get; set; }

    /// <summary>
    /// Positive = Due
    /// Negative = Advance
    /// Zero = Settled
    /// </summary>
    public decimal NetBalance { get; set; }

    /// <summary>
    /// Absolute value of NetBalance.
    /// </summary>
    public decimal BalanceAmount { get; set; }

    /// <summary>
    /// Due / Advance / Settled
    /// </summary>
    public string BalanceStatus { get; set; } = string.Empty;
}