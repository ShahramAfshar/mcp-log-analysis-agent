using LogAgent.Contracts;

namespace LogAgent.McpServer.Services;



public interface ILogProvider
{
    Task<GetLogsResponse> GetLogsAsync(string serviceName, int minutesAgo, CancellationToken ct = default);
}


public sealed class FakeLogProvider : ILogProvider
{
    public Task<GetLogsResponse> GetLogsAsync(string serviceName, int minutesAgo, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(serviceName))
            throw new ArgumentException("serviceName is required.", nameof(serviceName));

        if (minutesAgo <= 0)
            throw new ArgumentException("minutesAgo must be greater than zero.", nameof(minutesAgo));

        // شبیه‌سازی پاسخ Elasticsearch
        var raw = "[ERROR] - PaymentService - Database connection timeout after 30000ms on SQL-Server-01";

        var response = new GetLogsResponse
        {
            RawLog = raw,
            Level = "ERROR",
            Service = "PaymentService",
            ErrorType = "Database connection timeout",
            TimeoutMs = 30000,
            TargetServer = "SQL-Server-01"
        };

        return Task.FromResult(response);
    }
}