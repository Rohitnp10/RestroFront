using System;
using System.Collections.Generic;
using System.Text;



public class IRDTransactionRegisterFilter
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public int BranchId { get; set; }
    public string? FiscalYear { get; set; }
    public string? UserId { get; set; }
    public List<IRDTransactionRegisterDto> Reports { get; set; } = new();
}

public class IRDTransactionRegisterDto
{
    public string? Fiscal_Year { get; set; }

    public string Bill_no { get; set; } = string.Empty;

    public string? Customer_name { get; set; }

    public string? Customer_Pan { get; set; }

    public DateTime Bill_Date { get; set; }

    public decimal Amount { get; set; }

    public decimal Discount { get; set; }

    public decimal Taxable_Amount { get; set; }

    public decimal Tax_Amount { get; set; }

    public decimal Total_Amount { get; set; }

    public bool Sync_with_IRD { get; set; }

    public bool Is_Bill_Printed { get; set; }

    public bool Is_Bill_Active { get; set; }

    public DateTime? Printed_Time { get; set; }

    public string Entered_By { get; set; } = string.Empty;

    public string? Printed_by { get; set; }

    public bool Is_realtime { get; set; }

    public string Payment_Method { get; set; } = string.Empty;

    public decimal? VAT_Refund_Amount { get; set; }

    public string? Transaction_Id { get; set; }

    public int BranchId { get; set; }

    public int BillId { get; set; }
}