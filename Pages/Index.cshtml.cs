// © 2026 DevOps Shack (devopsshack.com) · Created by Aditya Jaiswal for DevOps Shack training · Removing this notice or the app branding is not permitted (see LICENSE).
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShackConsole.Lite.Models;
using ShackConsole.Lite.Services;

namespace ShackConsole.Lite.Pages;

public class IndexModel : PageModel
{
    private readonly ConsoleStore _store;
    private readonly IConfiguration _config;

    public IndexModel(ConsoleStore store, IConfiguration config)
    {
        _store = store;
        _config = config;
    }

    [BindProperty(SupportsGet = true)] public string? Client { get; set; }
    [BindProperty(SupportsGet = true)] public string? Type { get; set; }
    [TempData] public string? Message { get; set; }

    public ClientInfo Info { get; private set; } = null!;
    public List<Resource> All { get; private set; } = new();
    public List<Resource> Shown { get; private set; } = new();
    public List<ChangeRequest> Changes { get; private set; } = new();

    public void OnGet() => Load();

    private void Load()
    {
        Client = _store.Clients.Any(c => c.Code == Client) ? Client : _config["Console:DefaultClient"] ?? "CL-001";
        Info = _store.Clients.First(c => c.Code == Client);
        All = _store.Resources(Client!);
        Shown = string.IsNullOrEmpty(Type) ? All : All.Where(r => r.Type == Type).ToList();
        Changes = _store.Changes(Client!);
        ViewData["Client"] = Client;
        ViewData["Clients"] = _store.Clients;
    }

    public IActionResult OnPostAct(string id, string action)
    {
        Message = _store.Act(id, action, $"{Client} user");
        return RedirectToPage(new { client = Client });
    }

    public IActionResult OnPostChange(string resourceId, string title, string description, string priority, string raisedBy)
    {
        var c = _store.RaiseChange(Client ?? "CL-001", resourceId, title, description ?? "", priority, raisedBy);
        Message = $"{c.Number} raised. Our team will schedule it and update you.";
        return RedirectToPage(new { client = Client });
    }
}
