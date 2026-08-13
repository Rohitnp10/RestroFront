namespace RestaurantManagementSystem.Application.DTOs.Printing;

public class PrinterStatusDto
{
    public int PrinterId { get; set; }
    public string Name { get; set; } = "";
    public int TokenTypeId { get; set; }
    public string TokenTypeName { get; set; } = "";
    public bool IsActive { get; set; }

    // Raw value as last reported by the agent's heartbeat
    public bool IsOnlineRaw { get; set; }

    // What the UI should actually show — accounts for a stale/dead agent
    public bool IsOnlineEffective { get; set; }

    public DateTime? LastPingTime { get; set; }
    public string StatusLabel { get; set; } = "";   // "Online" / "Offline" / "Unknown" / "Stale"
}