using LogAgent.AgentClient.Mcp;
using LogAgent.AgentClient.Tests.TestUtils;
using LogAgent.Contracts;
using System.Net;
using System.Net.Http.Json;

namespace LogAgent.AgentClient.Tests.Mcp;


public class HttpMcpClientTests
{
    [Fact]
    public async Task Should_Return_Tools_List()
    {
        var handler = new MockHttpMessageHandler
        {
            Handler = req =>
            {
                if (req.RequestUri!.AbsolutePath == "/tools")
                {
                    var tools = new[]
                    {
                        new AvailableTool
                        {
                            Name = "GetLogs",
                            Description = "Test",
                            Parameters = new Dictionary<string, string>()
                        }
                    };

                    return new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = JsonContent.Create(tools)
                    };
                }

                return new HttpResponseMessage(HttpStatusCode.NotFound);
            }
        };

        var client = new HttpClient(handler)
        {
            BaseAddress = new Uri("http://localhost:5143")
        };

        var mcp = new HttpMcpClient(client);

        var toolsList = await mcp.ListToolsAsync();

        Assert.Single(toolsList);
        Assert.Equal("GetLogs", toolsList.First().Name);
    }

    [Fact]
    public async Task Should_Call_GetLogs()
    {
        var handler = new MockHttpMessageHandler
        {
            Handler = req =>
            {
                if (req.RequestUri!.AbsolutePath == "/tools/GetLogs")
                {
                    var response = new GetLogsResponse
                    {
                        RawLog = "test log",
                        Level = "ERROR",
                        Service = "PaymentService",
                        ErrorType = "Timeout",
                        TimeoutMs = 30000,
                        TargetServer = "SQL-Server-01"
                    };

                    return new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = JsonContent.Create(response)
                    };
                }

                return new HttpResponseMessage(HttpStatusCode.NotFound);
            }
        };

        var client = new HttpClient(handler)
        {
            BaseAddress = new Uri("http://localhost:5143")
        };

        var mcp = new HttpMcpClient(client);

        var toolCall = new ToolCall
        {
            Name = "GetLogs",
            Arguments = new Dictionary<string, object>
            {
                ["serviceName"] = "PaymentService",
                ["minutesAgo"] = 15
            }
        };

        var result = await mcp.CallGetLogsAsync(toolCall);

        Assert.NotNull(result);
        Assert.Equal("test log", result!.RawLog);
    }
}