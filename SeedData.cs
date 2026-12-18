// © 2026 DevOps Shack (devopsshack.com) · Created by Aditya Jaiswal for DevOps Shack training · Removing this notice or the app branding is not permitted (see LICENSE).
using ShackConsole.Lite.Models;

namespace ShackConsole.Lite;

/// <summary>
/// Sample clients, provisioned resources and change requests. The clients and engagement IDs
/// are the same ones used in ShackPulse, ShackRequest and ShackBill.
/// </summary>
public static class SeedData
{
    public static readonly List<ClientInfo> Clients = new()
    {
        new("CL-001", "Zenith Retail Pvt Ltd", "ENG-2026-101", "Gold (24x7)"),
        new("CL-002", "PayWave Fintech", "ENG-2026-102", "Platinum (24x7 + TAM)"),
        new("CL-003", "Medisync Health", "ENG-2026-103", "Gold (24x7)"),
        new("CL-004", "Orbit Logistics", "ENG-2026-104", "Silver (8x5)"),
        new("CL-006", "Bharat Telecom Labs", "ENG-2026-106", "Gold (24x7)"),
    };

    private static Resource R(string id, string client, string name, string type, string region, string size, string env,
                              string status, double target, double uptime, int monthly, string notes = "")
    {
        var c = Clients.First(x => x.Code == client);
        var created = DateTime.UtcNow.Date.AddDays(-(id.Sum(ch => ch) % 200) - 20);
        return new Resource
        {
            ResourceId = id, ClientCode = client, ClientName = c.Name, EngagementId = c.EngagementId, Name = name, Type = type,
            Region = region, Size = size, Environment = env, Status = status, SlaTarget = target, Uptime30d = uptime,
            MonthlyCost = monthly, CostToDate = (int)(monthly * DateTime.UtcNow.Day / 30.0), CreatedAt = created, Notes = notes,
            Events = new List<ResourceEvent>
            {
                new() { At = created, Action = "PROVISIONED", By = "ShackCloud Ops", Note = "Delivered via service request" },
                new() { At = DateTime.UtcNow.AddDays(-3), Action = "PATCHED", By = "ShackCloud Ops", Note = "Monthly security patching" },
            }
        };
    }

    public static List<Resource> Resources() => new()
    {
        R("vm-zr-bastion-01", "CL-001", "Bastion host", "VM", "AWS ap-south-1 · Mumbai", "2 vCPU · 4 GB · Ubuntu 24.04", "Production", "Running", 99.9, 99.98, 4800),
        R("vm-zr-pay-01", "CL-001", "Payments app server 1", "VM", "AWS ap-south-1 · Mumbai", "4 vCPU · 16 GB · Ubuntu 24.04", "Production", "Running", 99.95, 99.99, 13000),
        R("vm-zr-pay-02", "CL-001", "Payments app server 2", "VM", "AWS ap-south-1 · Mumbai", "4 vCPU · 16 GB · Ubuntu 24.04", "Production", "Running", 99.95, 99.97, 13000),
        R("eks-zr-prod", "CL-001", "E-commerce EKS cluster", "K8S", "AWS ap-south-1 · Mumbai", "6 nodes · 8 vCPU / 32 GB · v1.32", "Production", "Running", 99.95, 99.97, 105000),
        R("rds-zr-orders", "CL-001", "Orders database", "DB", "AWS ap-south-1 · Mumbai", "PostgreSQL 16 · db.r6g.large · Multi-AZ", "Production", "Running", 99.95, 99.99, 38000),
        R("vm-zr-dev-01", "CL-001", "Developer sandbox", "VM", "AWS ap-south-1 · Mumbai", "2 vCPU · 8 GB · Ubuntu 24.04", "Development", "Stopped", 99.0, 97.2, 2100, "Stopped outside office hours to save cost"),
        R("eks-pw-prod", "CL-002", "UPI gateway cluster", "K8S", "AWS ap-south-1 · Mumbai", "12 nodes · 8 vCPU / 32 GB · v1.32", "Production", "Running", 99.95, 99.91, 204000, "Two node restarts on 3 Dec (see CHG-2002)"),
        R("eks-pw-dr", "CL-002", "DR cluster (warm standby)", "K8S", "AWS ap-south-2 · Hyderabad", "3 nodes · 8 vCPU / 32 GB · v1.32", "Production", "Running", 99.9, 99.95, 55500),
        R("mon-pw-obs", "CL-002", "Observability stack", "MON", "AWS ap-south-1 · Mumbai", "Prometheus + Grafana · 30 day retention", "Production", "Running", 99.9, 99.96, 33000),
        R("redis-pw-session", "CL-002", "Session cache", "DB", "AWS ap-south-1 · Mumbai", "Redis 7 · cache.r6g.large", "Production", "Degraded", 99.95, 99.62, 22000, "Memory pressure alerts - scale-up planned"),
        R("aks-ms-dev", "CL-003", "Patient portal AKS (dev)", "K8S", "Azure Central India · Pune", "3 nodes · 4 vCPU / 16 GB · v1.31", "Development", "Running", 99.5, 99.8, 31500),
        R("aks-ms-prod", "CL-003", "Patient portal AKS (prod)", "K8S", "Azure Central India · Pune", "4 nodes · 8 vCPU / 32 GB · v1.31", "Production", "Running", 99.95, 99.98, 72000),
        R("pg-ms-portal", "CL-003", "Patient records database", "DB", "Azure Central India · Pune", "Azure PostgreSQL Flexible · GP 4 vCore", "Production", "Running", 99.95, 99.99, 41000),
        R("vm-ms-jump", "CL-003", "Jump box", "VM", "Azure Central India · Pune", "2 vCPU · 4 GB · Ubuntu 24.04", "Production", "Stopped", 99.0, 99.4, 3900),
        R("vm-ol-runner-01", "CL-004", "GitHub Actions runner 1", "VM", "AWS ap-south-2 · Hyderabad", "4 vCPU · 16 GB · Ubuntu 24.04", "Development", "Running", 99.5, 99.7, 13000),
        R("vm-ol-runner-02", "CL-004", "GitHub Actions runner 2", "VM", "AWS ap-south-2 · Hyderabad", "4 vCPU · 16 GB · Ubuntu 24.04", "Development", "Running", 99.5, 99.1, 13000, "Disk filled up twice this month"),
        R("vm-bt-vault-01", "CL-006", "HashiCorp Vault server", "VM", "GCP asia-south1 · Mumbai", "4 vCPU · 16 GB · RHEL 9", "Production", "Running", 99.95, 99.99, 13000),
        R("gke-bt-prod", "CL-006", "Network apps GKE cluster", "K8S", "GCP asia-south1 · Mumbai", "5 nodes · 8 vCPU / 32 GB · v1.32", "Production", "Running", 99.95, 99.96, 88500),
    };

    public static List<ChangeRequest> Changes() => new()
    {
        new() { Number = "CHG-2001", ClientCode = "CL-001", ResourceId = "rds-zr-orders", Title = "Increase storage to 500 GB", Description = "Orders table growing faster after festive sale.", Priority = "Normal", Status = "Scheduled", RaisedBy = "Sanjay Rao", CreatedAt = DateTime.UtcNow.AddDays(-4) },
        new() { Number = "CHG-2002", ClientCode = "CL-002", ResourceId = "eks-pw-prod", Title = "Root-cause for node restarts on 3 Dec", Description = "Please share RCA and prevention steps.", Priority = "High", Status = "Open", RaisedBy = "Divya Menon", CreatedAt = DateTime.UtcNow.AddDays(-9) },
        new() { Number = "CHG-2003", ClientCode = "CL-002", ResourceId = "redis-pw-session", Title = "Scale session cache to r6g.xlarge", Description = "Approve scale-up during Sunday window.", Priority = "High", Status = "Open", RaisedBy = "Divya Menon", CreatedAt = DateTime.UtcNow.AddDays(-1) },
        new() { Number = "CHG-2004", ClientCode = "CL-003", ResourceId = "aks-ms-prod", Title = "Upgrade AKS to 1.32", Description = "Upgrade after dev validation.", Priority = "Normal", Status = "Done", RaisedBy = "Dr. Kiran Reddy", CreatedAt = DateTime.UtcNow.AddDays(-20) },
        new() { Number = "CHG-2005", ClientCode = "CL-004", ResourceId = "vm-ol-runner-02", Title = "Add 100 GB disk to runner 2", Description = "Builds fail when Docker cache fills the disk.", Priority = "Normal", Status = "Open", RaisedBy = "Prakash Jain", CreatedAt = DateTime.UtcNow.AddDays(-2) },
    };
}
