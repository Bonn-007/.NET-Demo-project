// © 2026 DevOps Shack (devopsshack.com) · Created by Aditya Jaiswal for DevOps Shack training · Removing this notice or the app branding is not permitted (see LICENSE).
namespace ShackConsole.Lite.Models;

/// <summary>A cloud resource we provisioned and run for a client.</summary>
public class Resource
{
    public string ResourceId { get; set; } = "";
    public string ClientCode { get; set; } = "";
    public string ClientName { get; set; } = "";
    public string EngagementId { get; set; } = "";
    public string Name { get; set; } = "";
    public string Type { get; set; } = "VM";            // VM, K8S, DB, MON
    public string Region { get; set; } = "";
    public string Size { get; set; } = "";
    public string Environment { get; set; } = "";
    public string Status { get; set; } = "Running";     // Running, Stopped, Degraded, Restarting
    public double SlaTarget { get; set; }               // e.g. 99.95 (%)
    public double Uptime30d { get; set; }               // measured uptime, last 30 days (%)
    public int MonthlyCost { get; set; }                // INR
    public int CostToDate { get; set; }                 // INR, this month so far
    public string Notes { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public List<ResourceEvent> Events { get; set; } = new();

    public bool SlaBreached => Uptime30d < SlaTarget;
}

public record ClientInfo(string Code, string Name, string EngagementId, string SupportPlan);

public class ResourceEvent
{
    public DateTime At { get; set; } = DateTime.UtcNow;
    public string Action { get; set; } = "";
    public string By { get; set; } = "";
    public string Note { get; set; } = "";
}

public class ChangeRequest
{
    public string Number { get; set; } = "";
    public string ClientCode { get; set; } = "";
    public string ResourceId { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Priority { get; set; } = "Normal";   // Low, Normal, High, Emergency
    public string Status { get; set; } = "Open";       // Open, Scheduled, Done
    public string RaisedBy { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
