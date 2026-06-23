using LogAgent.AgentClient.Agent;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogAgent.AgentClient.Tests.Agent;

public class LogAnalyzerTests
{
    [Fact]
    public void Should_Detect_Timeout_Error()
    {
        var log = "[ERROR] - PaymentService - Database connection timeout after 30000ms on SQL-Server-01";

        var result = LogAnalyzer.Analyze(log, 15);

        Assert.Contains("Timeout", result);
        Assert.Contains("SQL-Server-01", result);
        Assert.Contains("۱۵ دقیقه", result);
    }

    [Fact]
    public void Should_Handle_Unknown_Error()
    {
        var log = "[INFO] - PaymentService - Everything is OK";

        var result = LogAnalyzer.Analyze(log, 10);

        Assert.Contains("الگوی مشخصی", result);
    }
}