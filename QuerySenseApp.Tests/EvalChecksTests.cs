using QuerySenseApp.Application.Agent;
using QuerySenseApp.Application.Evals;
using QuerySenseApp.Application.Stages;
using Xunit;

namespace QuerySenseApp.Tests;

public class EvalChecksTests
{
    private static readonly object[] OneStage = { new List<StageDto> { new() { Recno = 200019, Title = "Test" } } };

    [Fact]
    public void Grounded_passes_when_the_id_comes_from_a_tool_result()
    {
        var check = EvalChecks.Grounded("Stage 200019 is the most overdue.", "Which is overdue?", OneStage);
        Assert.True(check.Passed);
    }

    [Fact]
    public void Grounded_fails_when_the_answer_invents_an_id()
    {
        var check = EvalChecks.Grounded("Stage 999999 is the most overdue.", "Which is overdue?", OneStage);
        Assert.False(check.Passed);
        Assert.Contains("999999", check.Detail);
    }

    [Fact]
    public void Grounded_allows_ids_the_user_typed_in_the_prompt()
    {
        var check = EvalChecks.Grounded("I found no stage 123456.", "Show stage 123456", Array.Empty<object?>());
        Assert.True(check.Passed);
    }

    [Fact]
    public void Expected_functions_reports_the_missing_ones()
    {
        var check = EvalChecks.ExpectedFunctionsCalled(new[] { "GetOverdueStages", "GetStageById" }, new[] { "GetOverdueStages" });
        Assert.False(check.Passed);
        Assert.Contains("GetStageById", check.Detail);
    }

    [Theory]
    [InlineData(4, 4, false, true)]
    [InlineData(4, 5, false, false)]
    [InlineData(4, 3, true, false)]   // hitting the guard's limit always fails the budget
    public void Step_budget_check(int budget, int steps, bool limitReached, bool expected)
    {
        Assert.Equal(expected, EvalChecks.WithinStepBudget(budget, steps, limitReached).Passed);
    }

    [Fact]
    public void Succeeded_reflects_the_response_flag()
    {
        Assert.True(EvalChecks.Succeeded(new AgentQueryResponse { Success = true }).Passed);
        Assert.False(EvalChecks.Succeeded(new AgentQueryResponse { Success = false, Message = "LLM unavailable" }).Passed);
    }
}
