using LogAgent.Contracts;
using System.Text.RegularExpressions;

namespace LogAgent.AgentClient.Agent;

public sealed class MockAgentModel : IAgentModel
{
    private readonly Dictionary<string, string> _serviceNameMap;

    public MockAgentModel()
    {
        _serviceNameMap = new(StringComparer.OrdinalIgnoreCase)
        {
            ["سرویس پرداخت"] = "PaymentService",
            ["پرداخت"] = "PaymentService"
        };
    }

    public Task<AgentDecision> DecideAsync(
        string userMessage,
        IReadOnlyCollection<AvailableTool> tools,
        CancellationToken cancellationToken = default)
    {
        // انتخاب ابزار GetLogs
        var getLogsTool = tools.FirstOrDefault(t =>
            t.Name.Equals("GetLogs", StringComparison.OrdinalIgnoreCase));

        if (getLogsTool is null)
        {
            return Task.FromResult(new AgentDecision
            {
                FinalAnswer = "هیچ ابزاری برای تحلیل لاگ در MCP Server ثبت نشده است."
            });
        }

        // استخراج سرویس
        var serviceName = ExtractServiceName(userMessage);
        if (serviceName is null)
        {
            return Task.FromResult(new AgentDecision
            {
                FinalAnswer = "نام سرویس در سؤال مشخص نیست. لطفاً نام سرویس را دقیق‌تر بیان کنید."
            });
        }

        // استخراج بازه زمانی
        var minutesAgo = ExtractMinutesAgo(userMessage);
        if (minutesAgo is null)
        {
            return Task.FromResult(new AgentDecision
            {
                FinalAnswer = "بازه زمانی مشخص نشده است. لطفاً بفرمایید در چند دقیقه گذشته؟"
            });
        }

        var toolCall = new ToolCall
        {
            Name = getLogsTool.Name,
            Arguments = new Dictionary<string, object>
            {
                ["serviceName"] = serviceName,
                ["minutesAgo"] = minutesAgo.Value
            }
        };

        return Task.FromResult(new AgentDecision { ToolCall = toolCall });
    }

    private string? ExtractServiceName(string userMessage)
    {
        foreach (var kv in _serviceNameMap)
        {
            if (userMessage.Contains(kv.Key, StringComparison.OrdinalIgnoreCase))
                return kv.Value;
        }

        return null;
    }

    private int? ExtractMinutesAgo(string userMessage)
    {
        var match = Regex.Match(userMessage, @"(\d+)\s*دقیقه");
        if (match.Success && int.TryParse(match.Groups[1].Value, out var m))
            return m;

        return null;
    }
}
