using System;
using System.Collections.Generic;
using System.Text;


public class OrderCancellationDto
{
    public int OrdersId { get; set; }

    public int OrdersDetailId { get; set; }

    public int Quantity { get; set; }
    public string? CancellationRemarks { get; set; }

    public string? UserId { get; set; }
    public string? Mode { get; set; }
}
