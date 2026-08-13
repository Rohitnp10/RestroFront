using System;
using System.Collections.Generic;
using System.Text;


public class BillItemPrintDetailsDto
{
    public int OrdersDetailId { get; set; }

    public int MenuId { get; set; }

    public string MenuName { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal Amount { get; set; }
}