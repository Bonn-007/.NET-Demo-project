# Project 04 · ShackConsole Lite (C# · .NET 8 · ASP.NET Core Razor Pages)

> **DevOps Shack · Build Tools Module.** This project is training material by [DevOps Shack](https://devopsshack.com), © 2026, created by Aditya Jaiswal. Keep the branding intact (see [`LICENSE`](LICENSE)).

**ShackConsole** is the portal our clients use after we deliver, to see and manage everything we run for them: VMs, Kubernetes clusters, databases and monitoring stacks, with their uptime against the SLA, this month's cost, and change requests.

| At a glance | |
|---|---|
| **Number of tiers** | **1**: one .NET process (Kestrel web server + Razor Pages + data) |
| **Number of layers** | **3**: presentation (Razor Pages), business logic (rules in `ConsoleStore` and `Models`), data (in-memory lists) |
| **Does it have an API?** | A small **read-only JSON API** (`/api/info`, `/api/resources`) plus `/health`, for scripts and monitoring. The web pages do **not** use it. |
| **Database** | **None.** Resources and change requests are kept in memory and reset on restart. |
| **Build tool** | the `dotnet` CLI, with `ShackConsole.Lite.csproj` as the project file (NuGet for packages) |
| **What the build produces** | `publish/ShackConsole.Lite.dll` (+ config files), or one self-contained executable |
| **Port** | 5050 |

Project 08 is version 2 of this same application, split into 3 tiers (React on Nginx + .NET API + MongoDB).

---

## Contents

1. [About this application](#1-about-this-application)
2. [Tiers explained](#2-tiers-explained)
3. [Layers explained](#3-layers-explained)
4. [Does this application have an API?](#4-does-this-application-have-an-api)
5. [The technology stack, explained for DevOps engineers](#5-the-technology-stack-explained-for-devops-engineers)
6. [Run it locally, end to end: every command explained](#6-run-it-locally-end-to-end-every-command-explained)
7. [Run the unit tests](#7-run-the-unit-tests)
8. [Code tour and configuration](#8-code-tour-and-configuration)
9. [Common errors](#9-common-errors)
10. [What a DevOps engineer should take away](#10-what-a-devops-engineer-should-take-away)

---

## 1. About this application

Without a client portal, clients email us: "is our cluster healthy?", "what did this month cost?", "can you restart the jump box?". ShackConsole answers those questions self-service and keeps our SLA performance transparent.

**Who uses it**

- **Client engineering teams** check the status and uptime of their resources, start or stop VMs and databases, and raise change requests.
- **Client managers** check this month's cost and whether we meet the SLA in their contract.
- **Our ops team** read the change requests clients raise and use the uptime-vs-SLA view in service reviews.

**What you can do in it**

- Pick a client from the dropdown. This demo has no login.
- See the overview: resources running, SLA met or breached over the last 30 days, cost this month vs the monthly estimate, and open change requests.
- List every resource with its region, size, environment, status and month-to-date cost.
- **Start, stop or restart** VMs and databases. Each action is logged in the resource's history.
- Open a resource to see its activity history and our team's notes.
- Raise a change request (for example "Add 100 GB disk") and follow its status.

The app starts with 5 clients, their resources and 5 change requests (CHG-2001 to CHG-2005). The clients and engagement IDs are the same as in ShackPulse, ShackRequest and ShackBill.

---

## 2. Tiers explained

### 2.1 What a tier is

A **tier** is a component you deploy separately. It runs as its **own process**, usually has its **own port**, and can be started, stopped, scaled and upgraded on its own.

To count tiers, list the components you deploy separately and group the ones with the same technical role (web server, application server, cache, queue, worker, database). The number of groups is the number of tiers.

The user's web browser is **not** counted. We count only what **we** deploy and run.

### 2.2 Common tier patterns

| Tiers | What runs separately | Example in this module |
|---|---|---|
| **1-tier** | One program does everything | Projects **01–04** (the Lite apps) |
| **3-tier** | Web tier (frontend server) → application tier (API) → data tier (database server) | Projects **05–08** |
| **4-tier** | 3-tier plus a cache tier (Redis) | Project **09** |
| **5-tier** | 4-tier plus a background worker tier | Project **10** |

### 2.3 This project has 1 tier

In production we start **one program**:

```bash
dotnet ShackConsole.Lite.dll
```

That one .NET process contains everything:

```
              ┌──────────── ONE process:  dotnet ShackConsole.Lite.dll  (port 5050) ────────────┐
              │                                                                                 │
Browser ─────▶│  Kestrel      ──▶  Razor Pages        ──▶  ConsoleStore rules  ──▶  List<Resource>  │
  :5050       │  (web server)      (HTML + handlers)       (start/stop, CHG-)      List<ChangeRequest>│
              │                                                                     (in memory)  │
              └─────────────────────────────────────────────────────────────────────────────────┘
```

- **Kestrel** is the web server built into every ASP.NET Core app. You do not install IIS or Nginx.
- **Razor Pages** build the HTML pages on the server.
- **`ConsoleStore`** holds the rules and the data. It is registered as a *singleton* in `Program.cs`: one shared object that lives as long as the process does. The data is two C# lists in that object, in the process's memory. There is no database server and no database file.

One program, one port: **1 tier**.

### 2.4 Strengths and limits of 1 tier

**Strengths:**

- One artifact (the `publish/` folder, or even one executable file).
- One command to start it, one process to monitor.

**Limits:**

- **The data is lost** on every restart or deploy.
- **No scaling out.** Two copies behind a load balancer would each have their own lists: a VM stopped through copy A would still show *Running* on copy B.
- **No separate scaling or releases.** The web part cannot be scaled or upgraded separately from the data.

Project 08 moves the data into MongoDB (its own tier) and the pages into a React frontend served by Nginx.

---

## 3. Layers explained

### 3.1 What a layer is

A **layer** is a type of work the application does. Every web application does three types of work: presentation, business logic and data. In the code, each layer is a group of files. You cannot start a layer on its own: the whole program starts, and all its layers run together.

- **Presentation layer.** The HTML pages and what happens when a user clicks.
- **Business logic layer.** The rules. For example: only VMs and databases can be started or stopped from the console; uptime below the SLA target means the SLA is breached; change requests are numbered CHG-2001, CHG-2002, …
- **Data layer.** Where the data is kept and how it is read and changed.

### 3.2 The layers in this project

| Layer | Its job here | Files |
|---|---|---|
| **Presentation** | Pages and their handlers | `Pages/Index.cshtml` + `Index.cshtml.cs` (overview, start/stop, change requests), `Pages/Resource.cshtml` + `.cs` (detail), `Pages/Shared/_Layout.cshtml`, `wwwroot/css/site.css` |
| **Business logic** | Start/stop/restart rules, change request numbers, SLA breached, cost so far | `Services/ConsoleStore.cs` (`Act()`, `RaiseChange()`), `Models/Models.cs` (`SlaBreached`) |
| **Data** | The resources, events and change requests | the two lists inside `ConsoleStore`, filled from `SeedData.cs` at start-up |

`appsettings.json` and `Program.cs` hold the settings and the start-up code (port, which services exist). They are configuration, not a layer.

In this small app, `ConsoleStore` holds both the rules and the data. In Project 08 the data part moves into MongoDB, and the store becomes a thin layer that talks to the database.

---

## 4. Does this application have an API?

### 4.1 What an API is

An **API** (here a JSON API over HTTP) is a set of URLs that return **data** (JSON) for **programs**, instead of HTML for people.

### 4.2 The answer for this project

**The web pages do not use an API.** ShackConsole Lite is a **server-rendered** application. Razor Pages build every page completely on the server and send finished HTML. The buttons are **plain HTML forms** that post to the page's own *handlers* (`OnPostAct`, `OnPostChange`). There is no JavaScript calling JSON endpoints. (Project 08 is the opposite: its React frontend gets everything from a JSON API.)

`Program.cs` also maps a **small read-only JSON API** and a health check for the operations side: quick checks with curl, monitoring and scripts. All of it is **GET only**. Every change goes through the pages.

### 4.3 Every URL in the application

**Pages and form handlers** (for people, they return HTML):

| Method and path | What it does |
|---|---|
| `GET /?client=CL-002&type=VM` | overview and resource list for a client, optionally filtered by type |
| `POST /?client=…&handler=Act` | start / stop / restart a resource (form fields `id`, `action`), then redirect (302) |
| `POST /?client=…&handler=Change` | raise a change request (form fields `resourceId`, `title`, `description`, `priority`, `raisedBy`), then redirect (302) |
| `GET /Resource?id=eks-pw-prod` | the detail page of one resource, with its history |

These POST handlers work only from the page itself. Each form carries a hidden **anti-forgery token**, so a POST without it (for example `curl -X POST`) gets **400 Bad Request**. That is expected.

**JSON and health endpoints** (for programs):

| Method and path | Returns |
|---|---|
| `GET /health` | `Healthy` (plain text) when the app is up. Mapped with `app.MapHealthChecks("/health")`. |
| `GET /api/info` | app name, version, environment, company, storage type and .NET version |
| `GET /api/resources?client=CL-002` | all resources of one client as JSON (default client `CL-001`) |
| `GET /api/brand` | DevOps Shack branding information |

---

## 5. The technology stack, explained for DevOps engineers

You don't need to be a C# developer to build and deploy this app. You do need to know what each piece is and which file controls it.

**.NET, the SDK and the runtime.** .NET is Microsoft's open-source platform for building applications, and **C#** is its main language. Like Java, C# is **compiled**.
- The **.NET SDK** is what you install to *build* code. It includes the `dotnet` command and the compiler.
- A server that only *runs* built apps needs just the **ASP.NET Core runtime**.
- This project targets **.NET 8**.

**The `dotnet` CLI.** One command for every step:
- `dotnet restore` downloads the dependencies;
- `dotnet build` compiles;
- `dotnet run` builds and starts the app (development);
- `dotnet test` runs the tests;
- `dotnet publish` produces the release folder.

These are the exact commands a CI pipeline runs.

**`.csproj` and NuGet.** `ShackConsole.Lite.csproj` is the project and dependency file, the .NET equivalent of `pom.xml` or `package.json`. Extra libraries would be listed as `PackageReference` entries and downloaded from **NuGet** (nuget.org) into `~/.nuget/packages`. This v1 needs **no** extra packages: everything it uses comes with ASP.NET Core.

**ASP.NET Core and Kestrel.** ASP.NET Core is the web framework of .NET. **Kestrel** is the web server built into every ASP.NET Core app, in the same role as embedded Tomcat in Project 01. The port comes from `"Urls": "http://0.0.0.0:5050"` in `appsettings.json`.

**Razor Pages.** Server-side HTML pages. Each `.cshtml` file is a template (HTML with C# inside), and its `.cshtml.cs` file holds the page's logic: `OnGet()` for showing the page, `OnPost<Name>()` for its forms. The pages are compiled into the app, so there is no separate frontend build.

**`appsettings.json` and environment variables.** `appsettings.json` is the configuration file. Any value can be overridden with an environment variable, using a double underscore for nesting (`Console__SupportEmail` overrides `Console:SupportEmail`). `ASPNETCORE_ENVIRONMENT` (Development or Production) decides whether `appsettings.Development.json` is loaded too.

**`launchSettings.json`.** Used **only** by `dotnet run` on a developer's machine. It sets `ASPNETCORE_ENVIRONMENT=Development`. A published app ignores this file, which is why it runs as *Production*.

---

## 6. Run it locally, end to end: every command explained

These commands are for **Ubuntu** (a VM, or WSL2 on Windows). Run them in order. After each command, the line below it tells you what it does and what you should see.

**Two ways to run a .NET app.** This section does both:

| | Development (your laptop) | Production (a server) |
|---|---|---|
| Command | `dotnet run` (Step 5) | `dotnet publish -c Release -o publish`, then `dotnet ShackConsole.Lite.dll` inside `publish/` (Step 8) |
| Needs | the .NET **SDK** and the source code | only the .NET **runtime** and the `publish/` folder |
| Compiles the code? | yes, when you start it (if something changed) | no: it runs files that were compiled by `dotnet publish` |
| Environment | `Development` (set by `Properties/launchSettings.json`) | `Production` (the .NET default) |
| Used by | developers while writing code | servers, CI/CD pipelines and Docker images |

**Where the build puts its files** (paths are inside the project folder):

| Command | Output | How to run it |
|---|---|---|
| `dotnet build` | `bin/Debug/net8.0/ShackConsole.Lite.dll` | only for checking that the code compiles |
| `dotnet build -c Release` | `bin/Release/net8.0/ShackConsole.Lite.dll` | `dotnet bin/Release/net8.0/ShackConsole.Lite.dll`, started from the project folder |
| `dotnet publish -c Release -o publish` | `publish/ShackConsole.Lite.dll`, plus `wwwroot/` and `appsettings.json` | `cd publish`, then `dotnet ShackConsole.Lite.dll` |

`obj/` is the compiler's temporary folder; nothing in it is run. Only `publish/` holds **everything** the app needs, including the `wwwroot/` CSS, which is why `publish/` is what goes to a server.

### Step 1: Install the .NET 8 SDK (once per machine)

```bash
sudo apt update
sudo apt install -y git curl libicu-dev
# .NET 8 SDK: Microsoft's install script (works on every Ubuntu version, including 26.04)
curl -sSL https://dot.net/v1/dotnet-install.sh -o dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --channel 8.0
echo 'export DOTNET_ROOT=$HOME/.dotnet' >> ~/.bashrc
echo 'export PATH=$PATH:$HOME/.dotnet' >> ~/.bashrc
source ~/.bashrc
```
We install .NET with **Microsoft's official install script**, because it works the same on every Ubuntu version. (Ubuntu 26.04's own package list only has .NET 10, so `apt install dotnet-sdk-8.0` fails there.)

- `libicu-dev` is the ICU library .NET uses for text, dates and number formats.
- `dotnet-install.sh --channel 8.0` downloads the latest .NET 8 SDK into `~/.dotnet` in your home folder. It includes the SDK **and** the ASP.NET Core runtime, and needs no `sudo`.
- The two `echo` lines add `DOTNET_ROOT` and `PATH` to `~/.bashrc`, so every new terminal finds the `dotnet` command. `source ~/.bashrc` applies them to this terminal now.

```bash
dotnet --list-sdks
dotnet --list-runtimes
```
- The first command must show an `8.0.x` SDK.
- The second shows the runtimes: `Microsoft.AspNetCore.App 8.0.x` and `Microsoft.NETCore.App 8.0.x`. A production server only needs these runtimes, not the SDK.

### Step 2: Get the code

```bash
git clone https://github.com/DevOps-Shack-BuildTools-CC-Projects/dotnet-shackconsole-lite.git
cd dotnet-shackconsole-lite
ls
```
You should see `ShackConsole.Lite.csproj`, `Program.cs`, `appsettings.json`, `Pages/`, `Services/`, `Models/`, `wwwroot/` and `tests/`. There is no `bin/`, `obj/` or `publish/` folder yet.

### Step 3: Restore the dependencies

```bash
dotnet restore
```
`dotnet` finds the one `.csproj` file in this folder, reads it and downloads any NuGet packages it lists into `~/.nuget/packages`. This app lists none, but restore still prepares the `obj/` folder (`project.assets.json`) that the build needs. You should see `Restored …/ShackConsole.Lite.csproj`.

The test project lives in its own folder (`tests/`), so it is not part of this restore or build. The tests have their own command (Section 7).

### Step 4: Build (compile)

```bash
dotnet build
```
This compiles the C# code and the Razor pages into `bin/Debug/net8.0/ShackConsole.Lite.dll`. You should see:

```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

`Debug` is the default configuration: no optimisation, extra debug information. Releases use `-c Release`, which writes the same file to `bin/Release/net8.0/` instead.

### Step 5: Run in development: `dotnet run`

```bash
dotnet run
```
`dotnet run` builds if needed, then starts the app using `Properties/launchSettings.json`, which sets `ASPNETCORE_ENVIRONMENT=Development`. The DevOps Shack banner prints, then:

```
info: Program[0]
      ShackConsole Lite starting in Development environment
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://0.0.0.0:5050
```

This is **developer mode**: `dotnet run` needs the SDK and the source code, rebuilds when needed, and runs in the Development environment. A server never runs `dotnet run`. It runs the published DLL with `dotnet ShackConsole.Lite.dll` (Step 8), which needs only the runtime.

### Step 6: Use it in the browser

Open **http://localhost:5050**. On a cloud VM, open `http://<VM-PUBLIC-IP>:5050` and allow port 5050 in the security group or firewall.

1. Switch the client to **PayWave Fintech**. The UPI gateway cluster and the session cache are below their SLA.
2. Switch to **Orbit Logistics**, stop a VM, then start it again. The message at the top confirms each action.
3. Click a resource name to see its activity history, including your stop and start.
4. Try **Stop** on a Kubernetes cluster: it is refused, because clusters are managed through change requests.
5. Raise a change request and see it get the next CHG number.

### Step 7: Check it from a second terminal

```bash
curl -s localhost:5050/health
curl -s localhost:5050/api/info
```
You should see `Healthy` and `"environment":"Development"`. Section 4.3 lists every URL.

Stop the app with **Ctrl+C**.

### Step 8: Run in production: publish the release, then run the DLL

```bash
dotnet publish -c Release -o publish
```
This is the step a CI pipeline runs to create the deployable artifact:
- `-c Release` compiles with optimisations;
- `-o publish` puts **everything the app needs to run** into one folder.

```bash
ls publish/
```
You should see `ShackConsole.Lite.dll` (our code), `ShackConsole.Lite` (a small Linux launcher), `appsettings.json`, `appsettings.Development.json`, `wwwroot/` (CSS) and a few `.json` files that tell the runtime how to start the app.

The file a server runs is **`publish/ShackConsole.Lite.dll`**, full path `~/dotnet-shackconsole-lite/publish/ShackConsole.Lite.dll`.

```bash
cd publish
dotnet ShackConsole.Lite.dll
```
This starts the app **from the release folder**, the way a server runs it: no SDK, no source code and no `dotnet run`. `./ShackConsole.Lite` (the launcher) does the same thing. The log now says `starting in Production environment`, because `launchSettings.json` is not used outside `dotnet run`, and .NET's default environment is Production.

```bash
curl -s localhost:5050/api/info
```
Run this in a second terminal: it now shows `"environment":"Production"`.

Copy the `publish/` folder to any Linux server that has the ASP.NET Core 8 runtime, and the same command works there.

### Step 9: Change settings without rebuilding

Run these from the `publish/` folder:

```bash
URLS="http://0.0.0.0:7000" dotnet ShackConsole.Lite.dll
dotnet ShackConsole.Lite.dll --urls http://0.0.0.0:7001
Console__CompanyName="Acme Cloud" dotnet ShackConsole.Lite.dll
ASPNETCORE_ENVIRONMENT=Development dotnet ShackConsole.Lite.dll
```
- The first line changes the port with an environment variable.
- The second changes the port with a command-line argument.
- The third changes a nested setting; `__` stands for the `:` in `Console:CompanyName`. Check it with `curl -s localhost:5050/api/info`.
- The fourth switches to the Development environment, so `appsettings.Development.json` is loaded too.

> **Real-world gotcha:** `ASPNETCORE_URLS=http://0.0.0.0:7000 dotnet ShackConsole.Lite.dll` still listens on **5050**. Variables with the `ASPNETCORE_` prefix are read **before** `appsettings.json`, so the `"Urls"` value in the file wins over them. Plain environment variables (`URLS`) and command-line arguments are read **after** the file, so they win. The full order is `ASPNETCORE_*` variables → `appsettings.json` → `appsettings.{Environment}.json` → other environment variables → command-line arguments, and the last one wins. When a port "won't change", check this order first.

### Step 10: Publish one self-contained executable (optional)

```bash
cd ..   # back to the project folder
dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true -o publish-single
ls -lh publish-single/
./publish-single/ShackConsole.Lite
```
- `-r linux-x64` builds for one operating system and CPU type.
- `--self-contained true` packs **the .NET runtime itself** into the output.
- `-p:PublishSingleFile=true` merges everything into one file.

`ShackConsole.Lite` is now a single executable of about 70–100 MB. It runs on a Linux x64 machine with **no .NET installed at all**. Keep `appsettings.json` and `wwwroot/` next to it; the publish folder already has them.

| | Framework-dependent (Step 8) | Self-contained single file (Step 10) |
|---|---|---|
| Output | `ShackConsole.Lite.dll` + a few files | one executable |
| Server needs | the ASP.NET Core 8 runtime | nothing |
| Runs on | any OS with .NET 8 | only the OS/CPU you chose (`linux-x64`, `win-x64`, `linux-arm64`, …) |
| Size | small (under 1 MB of our code) | ~70–100 MB |

### Step 11: Reset

Every restart resets the data to the sample data, because it lives in memory. To clean the build outputs:

```bash
rm -rf bin obj publish publish-single
```

---

## 7. Run the unit tests

A **unit test** checks one piece of logic on its own: no browser, no network, no running server. The CI pipeline runs the tests on every commit; if any test fails, the pipeline stops.

The test tool is **xUnit**, the most common .NET test framework. In .NET the tests are their **own project**: `tests/ShackConsole.Lite.Tests/ShackConsole.Lite.Tests.csproj`. It references the app project and gets xUnit from NuGet. The app's `.csproj` excludes the `tests/` folder, so the tests are never published with the app.

**The 9 tests**

```
tests/ShackConsole.Lite.Tests/
├── ConsoleStoreTests.cs   6 tests: a client sees only its own resources, stopping a VM sets Stopped and logs an event,
│                                   starting sets Running, Kubernetes clusters cannot be stopped,
│                                   unknown resource → "not found", a change request gets the next CHG- number
└── SlaTests.cs            3 tests ([Theory] with 3 inputs): uptime below the SLA target = breached
```

xUnit runs every method marked `[Fact]` (one test) or `[Theory]` (the same test with several inputs).

```bash
dotnet test tests/ShackConsole.Lite.Tests
```
This restores xUnit from NuGet (the first time), builds the app **and** the test project, then runs the tests. What you should see:

```
Passed!  - Failed:     0, Passed:     9, Skipped:     0, Total:     9
```

Useful options:
- `dotnet test tests/ShackConsole.Lite.Tests --logger "trx"` writes a `.trx` report file into `TestResults/`, which Azure DevOps and Jenkins can display.
- `dotnet test tests/ShackConsole.Lite.Tests -v normal` prints every test name.

---

## 8. Code tour and configuration

```
dotnet-shackconsole-lite/
├── ShackConsole.Lite.csproj        ◀ PROJECT + DEPENDENCY file (target net8.0, no NuGet packages)
├── Program.cs                      ◀ ENTRY POINT: registers services, maps pages + /health + /api, starts Kestrel
├── appsettings.json                ◀ CONFIGURATION: port, company settings
├── appsettings.Development.json    extra settings, loaded only in the Development environment
├── Properties/launchSettings.json  used ONLY by "dotnet run" on a developer machine
├── Pages/                          presentation: Index (overview + forms), Resource (detail), Shared/_Layout
├── Services/ConsoleStore.cs        business logic + in-memory data (a singleton)
├── Models/Models.cs                Resource, ResourceEvent, ChangeRequest, ClientInfo
├── SeedData.cs                     sample clients, resources and change requests
├── Brand.cs                        DevOps Shack branding (do not remove)
├── wwwroot/                        static files (CSS, branding)
├── tests/ShackConsole.Lite.Tests/  the unit test project (Section 7)
├── bin/ obj/                       ◀ BUILD folders (dotnet build, not in git)
└── publish/                        ◀ RELEASE OUTPUT (dotnet publish, not in git)
```

**What `Program.cs` does, line by line**

1. `DevOpsShackBrand.Verify()` checks the branding fingerprint before anything starts.
2. `WebApplication.CreateBuilder(args)` reads the configuration: `appsettings.json`, `appsettings.{Environment}.json`, environment variables and command-line arguments.
3. `AddRazorPages()`, `AddSingleton<ConsoleStore>()` and `AddHealthChecks()` register what the app uses. *Singleton* means one `ConsoleStore` for the whole process, which is why all users see the same data.
4. `UseStaticFiles()`, `MapRazorPages()`, `MapHealthChecks("/health")` and the `MapGet("/api/…")` lines connect URLs to code.
5. `app.Run()` starts Kestrel on the configured URL and blocks until the app is stopped.

**The settings in `appsettings.json`**

| Setting | Value | Meaning |
|---|---|---|
| `Urls` | `http://0.0.0.0:5050` | where Kestrel listens. `0.0.0.0` means reachable from other machines. Without this line Kestrel would use `http://localhost:5000`, reachable only from the VM itself. |
| `Console:CompanyName` | `ShackCloud Services` | shown in the pages and `/api/info` |
| `Console:SupportEmail` | `support@shackcloud.example` | shown to clients |
| `Console:DefaultClient` | `CL-001` | the client shown when none is selected |
| `Logging:LogLevel:Default` | `Information` (`Debug` in Development) | how much is logged |

---

## 9. Common errors

| Error | Cause and fix |
|---|---|
| `dotnet: command not found` | The SDK is not installed, or this terminal does not know where it is. Run Step 1, then `source ~/.bashrc` |
| `NETSDK1045: The current .NET SDK does not support targeting .NET 8.0` | An older SDK is installed. Install SDK 8 (Step 1) |
| `Failed to bind to address http://0.0.0.0:5050: address already in use` | Another program (maybe an earlier run) owns 5050. `ss -tlnp \| grep 5050`, stop it, or use `--urls http://0.0.0.0:5051` |
| The port doesn't change with `ASPNETCORE_URLS` | `"Urls"` in `appsettings.json` wins over it. Use `URLS=` or `--urls` (Section 6, Step 9) |
| `You must install or update .NET to run this application` | The server has no ASP.NET Core 8 runtime. Install it with `./dotnet-install.sh --channel 8.0 --runtime aspnetcore`, or use the self-contained publish |
| The page has no styling | The app was started from a folder without `wwwroot/`. Start it from the project folder or the `publish/` folder |
| A POST from curl returns 400 | Expected: the forms need an anti-forgery token (Section 4.3) |
| My stopped VMs are running again | Expected: the data is in memory and resets on restart |

---

## 10. What a DevOps engineer should take away

- **Count tiers by separately deployed components.** One `dotnet ShackConsole.Lite.dll` process means 1 tier, with 3 layers inside it.
- **The pages are server-rendered Razor Pages.** Their forms post to page handlers protected by anti-forgery tokens. The small JSON API and `/health` are for monitoring and scripts.
- **In any .NET repository, find these first:**
  - the dependency file (`.csproj`);
  - the entry point (`Program.cs`);
  - the configuration (`appsettings.json`);
  - the outputs (`bin/`, `publish/`).
- **The pipeline is `dotnet restore` → `dotnet build -c Release` → `dotnet test` → `dotnet publish -c Release -o publish`.** The `publish/` folder is the artifact.
- **`launchSettings.json` and `dotnet run` are for developer machines only.** Servers use `ASPNETCORE_ENVIRONMENT`, `URLS` / `--urls` and `__` environment variables.
- **The SDK goes on build machines and the runtime on servers.** A self-contained publish needs neither.
- **In-memory data is lost on restart and breaks with more than one copy.** Project 08 adds the data tier.

---

## DevOps Shack branding & license

This application is **DevOps Shack training material** (© 2026 DevOps Shack, created by Aditya Jaiswal). You may build, run and modify it, and show it in your portfolio as a project you implemented during DevOps Shack training. You may **not** remove the branding, claim it as your own work or republish it. See [`LICENSE`](LICENSE).

The branding is built into the application in several places. If you remove or change it, the app stops working:

- **On every page:** a DevOps Shack strip at the top and a "Built by DevOps Shack" badge in the corner. A guard script checks every 2 seconds that both are present and visible.
- **At start-up:** `DevOpsShackBrand.Verify()` runs first in `Program.cs`. If the branding text was changed, the app refuses to start (exit code 78).
- **On every page sent:** a middleware checks each HTML page before it leaves the server. A page without the branding is replaced with a "branding removed" page.
- **On every HTTP response:** the `X-Built-By`, `X-DevOps-Shack-Project` and `X-DevOps-Shack-Fingerprint` headers, plus the `GET /api/brand` endpoint.
- **Fingerprint `161fd73c`:** the brand name, URL and notice are hashed and checked against this value.
- **In the code:** every source file starts with a DevOps Shack copyright header, and the `.csproj` names DevOps Shack and Aditya Jaiswal.

```bash
curl -s localhost:5050/api/brand        # branding info with "intact": true
```
