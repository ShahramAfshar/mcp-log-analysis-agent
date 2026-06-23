namespace LogAgent.Contracts;

public sealed class GetLogsRequest
{
    public string ServiceName { get; init; } = default!;
    public int MinutesAgo { get; init; }
}
