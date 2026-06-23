using System.Net;
using LogAgent.AgentClient.Agent;
using LogAgent.AgentClient.Mcp;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Http;

namespace LogAgent.AgentClient;

internal class Program
{
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var host = Host.CreateDefaultBuilder(args)
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddConsole();
            })
            .ConfigureServices(services =>
            {
                // آدرس MCP Server API
                services.AddHttpClient<IMcpClient, HttpMcpClient>(client =>
                {
                    client.BaseAddress = new Uri("http://localhost:5143"); // مطابق Docker یا اجرای لوکال
                    client.Timeout = TimeSpan.FromSeconds(10);
                });

                services.AddSingleton<IAgentModel, MockAgentModel>();
            })
            .Build();

        var logger = host.Services.GetRequiredService<ILoggerFactory>().CreateLogger("AgentClient");
        var mcpClient = host.Services.GetRequiredService<IMcpClient>();
        var agentModel = host.Services.GetRequiredService<IAgentModel>();

        Console.WriteLine("سؤال خود را وارد کنید:");
        var userMessage = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(userMessage))
        {
            Console.WriteLine("سؤال خالی است.");
            return;
        }

        // Health Check MCP Server
        if (!await mcpClient.CheckHealthAsync())
        {
            Console.WriteLine("امکان اتصال به MCP Server وجود ندارد. لطفاً وضعیت سرویس را بررسی کنید.");
            return;
        }

        // دریافت لیست ابزارها
        var tools = await mcpClient.ListToolsAsync();
        if (tools.Count == 0)
        {
            Console.WriteLine("هیچ ابزاری در MCP Server ثبت نشده است.");
            return;
        }

        // تصمیم Agent
        var decision = await agentModel.DecideAsync(userMessage, tools);

        if (decision.ToolCall is null)
        {
            Console.WriteLine(decision.FinalAnswer ?? "نتوانستم تصمیمی بگیرم.");
            return;
        }

        // نمایش Tool Call برای Debug
        Console.WriteLine();
        Console.WriteLine("Tool Call انتخاب‌شده توسط Agent:");
        Console.WriteLine($"Name: {decision.ToolCall.Name}");
        foreach (var arg in decision.ToolCall.Arguments)
        {
            Console.WriteLine($"  {arg.Key}: {arg.Value}");
        }

        // فراخوانی GetLogs از MCP Server
        var logsResponse = await mcpClient.CallGetLogsAsync(decision.ToolCall);
        if (logsResponse is null)
        {
            Console.WriteLine("امکان دریافت لاگ‌ها از MCP Server وجود نداشت.");
            return;
        }

        // تحلیل لاگ
        var minutesAgo = Convert.ToInt32(decision.ToolCall.Arguments["minutesAgo"]);
        var finalAnswer = LogAnalyzer.Analyze(logsResponse.RawLog, minutesAgo);

        Console.WriteLine();
        Console.WriteLine("نتیجه تحلیل:");
        Console.WriteLine(finalAnswer);
    }
}
