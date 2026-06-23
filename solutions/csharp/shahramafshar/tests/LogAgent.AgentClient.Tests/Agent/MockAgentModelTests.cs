using LogAgent.AgentClient.Agent;
using LogAgent.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogAgent.AgentClient.Tests.Agent;

public class MockAgentModelTests
{
    private readonly MockAgentModel _model;
    private readonly List<AvailableTool> _tools;

    public MockAgentModelTests()
    {
        _model = new MockAgentModel();

        _tools = new()
        {
            new AvailableTool
            {
                Name = "GetLogs",
                Description = "Test tool",
                Parameters = new Dictionary<string, string>
                {
                    ["serviceName"] = "string",
                    ["minutesAgo"] = "int"
                }
            }
        };
    }

    [Fact]
    public async Task Should_Extract_Service_And_Minutes()
    {
        var decision = await _model.DecideAsync(
            "چرا سرویس پرداخت در ۱۵ دقیقه گذشته خطا می‌دهد؟",
            _tools);

        Assert.NotNull(decision.ToolCall);
        Assert.Equal("GetLogs", decision.ToolCall!.Name);
        Assert.Equal("PaymentService", decision.ToolCall.Arguments["serviceName"]);
        Assert.Equal(15, decision.ToolCall.Arguments["minutesAgo"]);
    }

    [Fact]
    public async Task Should_Return_Error_When_Service_Not_Found()
    {
        var decision = await _model.DecideAsync(
            "چرا سرویس گزارش‌گیری خطا می‌دهد؟",
            _tools);

        Assert.Null(decision.ToolCall);
        Assert.Contains("نام سرویس", decision.FinalAnswer);
    }

    [Fact]
    public async Task Should_Return_Error_When_Minutes_Not_Found()
    {
        var decision = await _model.DecideAsync(
            "چرا سرویس پرداخت خطا می‌دهد؟",
            _tools);

        Assert.Null(decision.ToolCall);
        Assert.Contains("بازه زمانی", decision.FinalAnswer);
    }
}