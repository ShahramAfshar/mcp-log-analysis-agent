namespace LogAgent.Contracts;

public sealed class GetLogsResponse
{
    public string RawLog { get; init; } = default!;
    public string Level { get; init; } = "ERROR";
    public string Service { get; init; } = default!;
    public string ErrorType { get; init; } = default!;
    public int TimeoutMs { get; init; }
    public string TargetServer { get; init; } = default!;
}