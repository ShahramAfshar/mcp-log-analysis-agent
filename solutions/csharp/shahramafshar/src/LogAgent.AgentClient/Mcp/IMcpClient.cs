using LogAgent.Contracts;
using System.Net.Http.Json;

namespace LogAgent.AgentClient.Mcp;

public interface IMcpClient
{
    Task<IReadOnlyCollection<AvailableTool>> ListToolsAsync(CancellationToken ct = default);
    Task<GetLogsResponse?> CallGetLogsAsync(ToolCall call, CancellationToken ct = default);
    Task<bool> CheckHealthAsync(CancellationToken ct = default);
}


public sealed class HttpMcpClient : IMcpClient
{
    private readonly HttpClient _httpClient;

    public HttpMcpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> CheckHealthAsync(CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.GetAsync("/health", ct);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<IReadOnlyCollection<AvailableTool>> ListToolsAsync(CancellationToken ct = default)
    {
        var tools = await _httpClient.GetFromJsonAsync<List<AvailableTool>>("/tools", cancellationToken: ct);
        if (tools is null)
        {
          return  Array.Empty<AvailableTool>(); ;
        }
        return tools; 
    }

    public async Task<GetLogsResponse?> CallGetLogsAsync(ToolCall call, CancellationToken ct = default)
    {
        var request = new GetLogsRequest
        {
            ServiceName = call.Arguments["serviceName"].ToString()!,
            MinutesAgo = Convert.ToInt32(call.Arguments["minutesAgo"])
        };

        var response = await _httpClient.PostAsJsonAsync("/tools/GetLogs", request, ct);
        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(ct);
            Console.WriteLine($"[MCP ERROR] Status: {(int)response.StatusCode}, Body: {errorBody}");
            return null;
        }

        return await response.Content.ReadFromJsonAsync<GetLogsResponse>(cancellationToken: ct);
    }
}