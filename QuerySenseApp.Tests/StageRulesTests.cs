using QuerySenseApp.Domain;
using Xunit;

namespace QuerySenseApp.Tests;

public class StageRulesTests
{
    private static Stage Make(int? calc = null, int? used = null, DateTime? closed = null, int? remaining = null) => new()
    {
        Recno = 1, Calcdays = calc, Useddays = used, Closedate = closed, Remainingdays = remaining
    };

    [Fact]
    public void Open_stage_with_used_days_above_calculated_days_is_overdue()
    {
        var stage = Make(calc: 21, used: 25);
        Assert.True(stage.IsOverdue);
        Assert.Equal(4, stage.DaysOverdue);
    }

    [Theory]
    [InlineData(21, 21)]   // exactly on time
    [InlineData(21, 10)]   // within time
    [InlineData(null, 25)] // no calculated days
    [InlineData(21, null)] // no used days
    public void Stage_is_not_overdue_when_not_past_its_calculated_days(int? calc, int? used)
    {
        var stage = Make(calc, used);
        Assert.False(stage.IsOverdue);
        Assert.Equal(0, stage.DaysOverdue);
    }

    [Fact]
    public void Closed_stage_is_never_overdue()
    {
        var stage = Make(calc: 21, used: 99, closed: new DateTime(2024, 1, 1));
        Assert.True(stage.IsClosed);
        Assert.False(stage.IsOverdue);
        Assert.Equal(0, stage.DaysOverdue);
    }

    [Theory]
    [InlineData(0, 7, true)]    // due today
    [InlineData(7, 7, true)]    // last day of the window
    [InlineData(8, 7, false)]   // just outside
    [InlineData(-1, 7, false)]  // already past
    public void Due_within_window_is_inclusive_and_ignores_past_deadlines(int remaining, int days, bool expected)
    {
        Assert.Equal(expected, Make(remaining: remaining).IsDueWithin(days));
    }

    [Fact]
    public void Closed_stage_is_not_due_soon()
    {
        Assert.False(Make(remaining: 3, closed: new DateTime(2024, 1, 1)).IsDueWithin(7));
    }

    [Fact]
    public void Expression_form_of_the_rule_agrees_with_the_entity()
    {
        // The expression is what SQL uses, the property is what in-memory code uses: they must match.
        var overdueRule = StageRules.Overdue.Compile();
        foreach (var stage in new[] { Make(21, 25), Make(21, 21), Make(null, 5), Make(21, 30, new DateTime(2024, 1, 1)) })
        {
            Assert.Equal(overdueRule(stage), stage.IsOverdue);
        }
    }

    [Theory]
    [InlineData(0, null)]    // zero or less means no limit
    [InlineData(-5, null)]
    [InlineData(5, 5)]
    [InlineData(500, 50)]    // capped at the maximum page size
    public void Page_size_is_clamped(int requested, int? expected)
    {
        Assert.Equal(expected, StageRules.ClampPageSize(requested));
    }
}
