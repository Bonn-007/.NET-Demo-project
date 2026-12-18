// © 2026 DevOps Shack (devopsshack.com) · Created by Aditya Jaiswal for DevOps Shack training · Removing this notice or the app branding is not permitted (see LICENSE).
// =====================================================================
//  UNIT TESTS for the SLA rule: a resource breaches its SLA when its
//  measured uptime is below the contracted target. Run with:  dotnet test
// =====================================================================
using ShackConsole.Lite.Models;
using Xunit;

namespace ShackConsole.Lite.Tests;

public class SlaTests
{
    [Theory]
    [InlineData(99.95, 99.91, true)]    // below target  -> breached
    [InlineData(99.95, 99.95, false)]   // exactly target -> met
    [InlineData(99.90, 99.99, false)]   // above target  -> met
    public void Sla_is_breached_only_when_uptime_is_below_target(double target, double uptime, bool breached)
    {
        var resource = new Resource { SlaTarget = target, Uptime30d = uptime };
        Assert.Equal(breached, resource.SlaBreached);
    }
}
