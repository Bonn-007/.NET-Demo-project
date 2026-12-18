// © 2026 DevOps Shack (devopsshack.com) · Created by Aditya Jaiswal for DevOps Shack training · Removing this notice or the app branding is not permitted (see LICENSE).
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShackConsole.Lite.Models;
using ShackConsole.Lite.Services;

namespace ShackConsole.Lite.Pages;

public class ResourceModel : PageModel
{
    private readonly ConsoleStore _store;
    public ResourceModel(ConsoleStore store) => _store = store;

    public Resource R { get; private set; } = null!;

    public IActionResult OnGet(string id, string? client)
    {
        var r = _store.Find(id);
        if (r is null) return NotFound();
        R = r;
        ViewData["Client"] = r.ClientCode;
        ViewData["Clients"] = _store.Clients;
        return Page();
    }
}
