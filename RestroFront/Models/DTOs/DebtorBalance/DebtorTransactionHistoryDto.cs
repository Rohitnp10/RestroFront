using System;

public class DebtorTransactionHistoryDto
{
    public DateTime TransactionDate { get; set; }

    /// <summary>
    /// Bill, Advance Receipt, Receivable Receipt, etc.
    /// </summary>
    public string TransactionType { get; set; } = string.Empty;

    public string ReferenceNo { get; set; } = string.Empty;

    /// <summary>
    /// Amount increasing debtor's due (Credit Sale)
    /// </summary>
    public decimal DebitAmount { get; set; }

    /// <summary>
    /// Amount paid by or received from debtor
    /// </summary>
    public decimal CreditAmount { get; set; }

    /// <summary>
    /// Running balance after this transaction.
    /// Negative = Advance
    /// Positive = Due
    /// </summary>
    public decimal RunningBalance { get; set; }

    public string? Remarks { get; set; }
}