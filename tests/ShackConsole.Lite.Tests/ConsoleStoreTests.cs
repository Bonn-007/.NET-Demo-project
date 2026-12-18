// © 2026 DevOps Shack (devopsshack.com) · Created by Aditya Jaiswal for DevOps Shack training · Removing this notice or the app branding is not permitted (see LICENSE).
// =====================================================================
//  UNIT TESTS for the client console rules: which resources a client sees,
//  start / stop actions, and raising change requests.
//  xUnit: every method marked [Fact] is one test. Run with:  dotnet test
// =====================================================================
using ShackConsole.Lite.Services;
using Xunit;

namespace ShackConsole.Lite.Tests;

public class ConsoleStoreTests
{
    // a fresh in-memory store (with the sample data) for every test
    private readonly ConsoleStore _store = new();

    [Fact]
    public void Client_sees_only_their_own_resources()
    {
        var resources = _store.Resources("CL-001");
        Assert.NotEmpty(resources);
        Assert.All(resources, r => Assert.Equal("CL-001", r.ClientCode));
    }

    [Fact]
    public void Stopping_a_vm_sets_status_to_stopped_and_logs_an_event()
    {
        var eventsBefore = _store.Find("vm-zr-pay-01")!.Events.Count;

        _store.Act("vm-zr-pay-01", "stop", "Sanjay");

        var vm = _store.Find("vm-zr-pay-01")!;
        Assert.Equal("Stopped", vm.Status);
        Assert.Equal(eventsBefore + 1, vm.Events.Count);
        Assert.Equal("STOP", vm.Events.Last().Action);
    }

    [Fact]
    public void Starting_a_vm_sets_status_to_running()
    {
        _store.Act("vm-zr-pay-01", "stop", "Sanjay");
        _store.Act("vm-zr-pay-01", "start", "Sanjay");
        Assert.Equal("Running", _store.Find("vm-zr-pay-01")!.Status);
    }

    [Fact]
    public void Kubernetes_clusters_cannot_be_stopped_from_the_console()
    {
        var message = _store.Act("eks-zr-prod", "stop", "Sanjay");
        Assert.Contains("change requests", message);
        Assert.Equal("Running", _store.Find("eks-zr-prod")!.Status);
    }

    [Fact]
    public void Unknown_resource_returns_not_found()
    {
        Assert.Equal("Resource not found", _store.Act("does-not-exist", "stop", "Sanjay"));
    }

    [Fact]
    public void Raising_a_change_request_creates_an_open_chg_number()
    {
        var change = _store.RaiseChange("CL-001", "vm-zr-pay-01", "Resize to 8 vCPU", "Peak sale traffic", "High", "Sanjay");
        Assert.StartsWith("CHG-", change.Number);
        Assert.Equal("Open", change.Status);
        Assert.Contains(_store.Changes("CL-001"), c => c.Number == change.Number);
    }
}
