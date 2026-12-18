// © 2026 DevOps Shack (devopsshack.com) · Created by Aditya Jaiswal for DevOps Shack training · Removing this notice or the app branding is not permitted (see LICENSE).
// =====================================================================
//  Program.cs = ENTRY POINT of ShackConsole Lite.
//  (Top-level statements: the compiler wraps this file in a Main() method.)
//
//  dotnet run                              -> compiles and starts this file
//  dotnet publish/ShackConsole.Lite.dll    -> starts the compiled app
//
//  1. builder reads appsettings.json, appsettings.{Environment}.json,
//     environment variables and command-line args (later wins)
//  2. we register services (dependency injection)
//  3. app.Run() starts the Kestrel web server on the "Urls" value (5050)
// =====================================================================
using ShackConsole.Lite;
using ShackConsole.Lite.Services;

DevOpsShackBrand.Verify();   // refuses to start if the DevOps Shack branding was altered (see LICENSE)

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSingleton<ConsoleStore>();   // in-memory data, lives as long as the process
builder.Services.AddHealthChecks();

var app = builder.Build();
app.UseDevOpsShackBrand();   // DevOps Shack headers (+ page check) - do not remove (see LICENSE)
app.MapGet("/api/brand", () => DevOpsShackBrand.Info);

app.UseStaticFiles();      // serves wwwroot/ (css)
app.UseRouting();
app.MapRazorPages();       // HTML pages from Pages/
app.MapHealthChecks("/health");

// Small JSON API for quick checks with curl
app.MapGet("/api/resources", (string? client, ConsoleStore store) => store.Resources(client ?? "CL-001"));
app.MapGet("/api/info", (IConfiguration cfg, IWebHostEnvironment env) => new
{
    app = "shackconsole-lite",
    version = "1.0.0",
    environment = env.EnvironmentName,
    company = cfg["Console:CompanyName"],
    storage = "in-memory",
    dotnet = Environment.Version.ToString()
});

app.Logger.LogInformation("ShackConsole Lite starting in {Env} environment", app.Environment.EnvironmentName);
app.Run();
