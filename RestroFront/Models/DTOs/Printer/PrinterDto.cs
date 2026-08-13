using RestaurantManagementSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace RestaurantManagementSystem.Application.DTOs.Printer;

public class PrinterDto
{
    public int PrinterId { get; set; }

    public string Name { get; set; } = "";

    // Used when ConnectionType == Network
    public string IpAddress { get; set; } = "";

    public int? Port { get; set; } = 9100;

    public int TokenTypeId { get; set; }

    public bool IsActive { get; set; }

    public bool IsOnline { get; set; }

    public DateTime? LastPingTime { get; set; }

    public int OutletId { get; set; }
    public string? Status { get; set; }
    public ConnectionType ConnectionType { get; set; }

    // Used when ConnectionType == USB — the exact Windows printer name
    // as it appears in "Devices and Printers" on the outlet PC
    public string? PrinterName { get; set; }

    [ForeignKey(nameof(TokenTypeId))]
    public TokenTypeDto? TokenType { get; set; }

    // Computed, not mapped — used by the grouping/dispatch logic in Step 2.
    // Two Printer rows with the same GroupKey are physically the same device.
    [NotMapped]
    public string GroupKey => ConnectionType == ConnectionType.Network
        ? $"NET|{OutletId}|{IpAddress}:{Port}"
        : $"USB|{OutletId}|{PrinterName}";

    //Baseentity properties
    public int BranchId { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public DateTime? DeletedDate { get; set; }
    public string? ModifiedBy { get; set; }
    public string? DeleteBy { get; set; }

    public string? UserId { get; set; }
    public string? Mode { get; set; }
}
