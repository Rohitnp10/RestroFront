using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagementSystem.Application.DTOs.Setup;

public class OccupiedTableOrderDto
{
    public int OrdersId { get; set; }

    public string OrderNo { get; set; } = string.Empty;

    public decimal OrdersTotalAmount { get; set; }

    public int TableId { get; set; }

    public string TableName { get; set; } = string.Empty;
}