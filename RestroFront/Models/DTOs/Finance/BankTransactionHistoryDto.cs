using System;

public class BankTransactionSummaryDto
{
    public List<BankTransactionHistoryDto> Transactions { get; set; } = new List<BankTransactionHistoryDto>();
    public BankCurrentBalanceDto CurrentBalance { get; set; } = new BankCurrentBalanceDto();
}



public class BankTransactionHistoryDto
{
    public DateTime TransactionDate { get; set; }

    public string TransactionType { get; set; } = string.Empty;

    public string ReferenceNo { get; set; } = string.Empty;

    public decimal DebitAmount { get; set; }

    public decimal CreditAmount { get; set; }

    public decimal RunningBalance { get; set; }

    public string? Remarks { get; set; }
}

public class BankCurrentBalanceDto
{
    public decimal CurrentRunningBalance { get; set; }
}