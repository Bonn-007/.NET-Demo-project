// © 2026 DevOps Shack (devopsshack.com) · Created by Aditya Jaiswal for DevOps Shack training · Removing this notice or the app branding is not permitted (see LICENSE).
using ShackConsole.Lite.Models;

namespace ShackConsole.Lite.Services;

/// <summary>In-memory store. Registered as a singleton in Program.cs, so all data resets on restart.</summary>
public class ConsoleStore
{
    private readonly List<Resource> _resources = SeedData.Resources();
    private readonly List<ChangeRequest> _changes = SeedData.Changes();
    private readonly object _lock = new();

    public IReadOnlyList<ClientInfo> Clients => SeedData.Clients;

    public List<Resource> Resources(string client, string? type = null)
    {
        lock (_lock) return _resources.Where(r => r.ClientCode == client && (string.IsNullOrEmpty(type) || r.Type == type))
                                      .OrderBy(r => r.Type).ThenBy(r => r.Name).ToList();
    }

    public Resource? Find(string id)
    {
        lock (_lock) return _resources.FirstOrDefault(r => r.ResourceId == id);
    }

    public List<ChangeRequest> Changes(string client)
    {
        lock (_lock) return _changes.Where(c => c.ClientCode == client).OrderByDescending(c => c.CreatedAt).ToList();
    }

    /// <summary>start / stop / restart a resource and log it in the resource's event history.</summary>
    public string Act(string id, string action, string by)
    {
        lock (_lock)
        {
            var r = _resources.FirstOrDefault(x => x.ResourceId == id);
            if (r is null) return "Resource not found";
            if (r.Type is not ("VM" or "DB")) return $"{r.Type} resources are managed through change requests";
            r.Status = action switch
            {
                "start" => "Running",
                "stop" => "Stopped",
                "restart" => "Running",
                _ => r.Status
            };
            r.Events.Add(new ResourceEvent { Action = action.ToUpperInvariant(), By = by, Note = $"{action} requested from client console" });
            return $"{r.Name}: {action} done";
        }
    }

    public ChangeRequest RaiseChange(string client, string resourceId, string title, string description, string priority, string by)
    {
        lock (_lock)
        {
            var c = new ChangeRequest
            {
                Number = $"CHG-{2001 + _changes.Count}", ClientCode = client, ResourceId = resourceId, Title = title,
                Description = description, Priority = priority, RaisedBy = by
            };
            _changes.Add(c);
            return c;
        }
    }
}
