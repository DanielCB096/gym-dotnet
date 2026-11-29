using System;
using GymService.Modules.Access;
using Xunit;

namespace GymService.Tests;

public class ManualAccessPolicyTests
{
    private static readonly DateTime Today = new(2026, 11, 29);

    [Theory]
    [InlineData("active", "active", "2026-11-29", true)]
    [InlineData("active", "active", "2026-12-01", true)]
    [InlineData("active", "active", "2026-11-28", false)]
    [InlineData("active", "frozen", "2026-12-01", false)]
    [InlineData("active", "cancelled", "2026-12-01", false)]
    [InlineData("active", "", null, false)]
    [InlineData("inactive", "active", "2026-12-01", false)]
    public void AllowsEntry_Requires_Active_And_Current_Membership(
        string memberStatus, string membershipStatus, string? end, bool expected)
    {
        DateTime? membershipEnd = end == null ? null : DateTime.Parse(end);

        Assert.Equal(expected, ManualAccessPolicy.AllowsEntry(memberStatus, membershipStatus, membershipEnd, Today));
    }
}
