using System;
using System.Collections.Generic;
using System.Text;

public class SupplierTransactionHeadDto
{
    public List<SupplierTransactionHistoryDto> supplierTransactionHistoryDto { get; set; } = new();
    public SupplierCurrentBalance supplierCurrentBalance { get; set; } = new();
}

public class SupplierTransactionHistoryDto
{
    public DateTime TransactionDate { get; set; }
    public string TransactionType { get; set; }
    public string ReferenceNo { get; set; }
    public decimal PurchaseAmount { get; set; }
    public decimal PaymentAmount { get; set; }
    public decimal RunningBalance { get; set; }
    public string Remarks { get; set; }
    public string PaymentMethod { get; set; }
}


public class SupplierCurrentBalance
{
    public decimal CurrentRunningBalance { get; set; }
}
