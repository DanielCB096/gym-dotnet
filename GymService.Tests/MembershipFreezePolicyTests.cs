using System;
using GymService.Modules.Members;
using Xunit;

namespace GymService.Tests;

public class MembershipFreezePolicyTests
{
    [Theory]
    [InlineData("2026-11-28", "2026-12-05", 7)]
    [InlineData("2026-11-01", "2026-12-01", 30)]
    public void TryGetDays_Accepts_Allowed_Ranges(string start, string end, int expected)
    {
        var ok = MembershipFreezePolicy.TryGetDays(
            DateTime.Parse(start), DateTime.Parse(end), out var days, out var error);

        Assert.True(ok, error);
        Assert.Equal(expected, days);
        Assert.Empty(error);
    }

    [Theory]
    [InlineData("2026-11-28", "2026-12-04", 6)]
    [InlineData("2026-11-01", "2026-12-02", 31)]
    [InlineData("2026-11-28", "2026-11-28", 0)]
    [InlineData("2026-12-05", "2026-11-28", 7)]
    public void TryGetDays_Rejects_Out_Of_Range(string start, string end, int _)
    {
        var ok = MembershipFreezePolicy.TryGetDays(
            DateTime.Parse(start), DateTime.Parse(end), out _, out var error);

        Assert.False(ok);
        Assert.NotEmpty(error);
    }

    [Fact]
    public void Extend_Adds_Frozen_Days()
    {
        var end = new DateTime(2027, 1, 27);

        Assert.Equal(new DateTime(2027, 2, 3), MembershipFreezePolicy.Extend(end, 7));
        Assert.Equal(new DateTime(2027, 2, 26), MembershipFreezePolicy.Extend(end, 30));
    }

    [Fact]
    public void GetActualDays_Counts_Only_Days_Actually_Frozen()
    {
        var start = new DateTime(2026, 11, 28);
        var plannedEnd = new DateTime(2026, 12, 5);

        Assert.Equal(3, MembershipFreezePolicy.GetActualDays(start, plannedEnd, new DateTime(2026, 12, 1)));
        Assert.Equal(7, MembershipFreezePolicy.GetActualDays(start, plannedEnd, new DateTime(2026, 12, 10)));
        Assert.Equal(0, MembershipFreezePolicy.GetActualDays(start, plannedEnd, new DateTime(2026, 11, 27)));
        Assert.Equal(0, MembershipFreezePolicy.GetActualDays(start, plannedEnd, start));
    }
}
