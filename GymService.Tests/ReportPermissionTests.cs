using GymService.Services;
using Xunit;

namespace GymService.Tests;

public class ReportPermissionTests
{
    [Theory]
    [InlineData("/api/reports/cash/excel", "finance.view")]
    [InlineData("/api/reports/sales/excel", "sales.view")]
    [InlineData("/api/reports/members/excel", "members.view")]
    [InlineData("/api/reports/memberships/excel", "members.view")]
    [InlineData("/api/reports/attendance/excel", "access.view")]
    [InlineData("/api/reports/inventory/excel", "inventory.view")]
    [InlineData("/api/reports/kardex/excel", "inventory.view")]
    [InlineData("/api/reports/scheduled", "reports.view")]
    [InlineData("/api/reports/otro", "reports.view")]
    public void Reports_Use_Granular_Permissions(string path, string expected)
    {
        Assert.Equal(expected, PermissionMatrix.GetRequiredPermission(path, "GET"));
    }

    [Theory]
    [InlineData("cash", "finance.view")]
    [InlineData("sales", "sales.view")]
    [InlineData("members", "members.view")]
    [InlineData("memberships", "members.view")]
    [InlineData("attendance", "access.view")]
    [InlineData("inventory", "inventory.view")]
    [InlineData("kardex", "inventory.view")]
    [InlineData("otro", "reports.view")]
    public void Scheduled_Reports_Use_Granular_Permissions(string type, string expected)
    {
        Assert.Equal(expected, ReportPermissions.ForType(type));
    }
}
