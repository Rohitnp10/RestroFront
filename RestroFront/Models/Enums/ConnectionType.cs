using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagementSystem.Domain.Enums;

public enum ConnectionType
{
    Network = 1,   // ESC/POS over TCP (KOT/BOT/COT typically)
    USB = 2        // Local Windows printer name (BILL typically)
}
