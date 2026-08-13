using System;
using System.Collections.Generic;
using System.Text;


public class BillDetailsPrintDto
{
    // Header
    public int BillId { get; set; }
    public string BillNo { get; set; }

    public DateTime? BillDate { get; set; }

    public decimal SubTotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal VatAmount { get; set; }
    public decimal TotalAmount { get; set; }


    // Order Information
    public int OrdersId { get; set; }
    public string OrderNo { get; set; }

    public int? TableId { get; set; }

    public string? CustomerName { get; set; }
    public string TableName { get; set; }

    public string? ContactNo { get; set; }
    public string? Address { get; set; }
    public string? PanNo { get; set; }
    public string? CreatedBy { get; set; }
    public string? NepaliDate { get; set; }

    public int? Pax { get; set; }


    // Details
    public List<BillItemPrintDetailsDto> Items { get; set; } = new();
    //Company Information
    public CompanyDto Company { get; set; } = new();
}
