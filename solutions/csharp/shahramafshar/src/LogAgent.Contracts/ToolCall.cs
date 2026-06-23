namespace LogAgent.Contracts;

public sealed class ToolCall
{
    public required string Name { get; init; }
    public required Dictionary<string, object> Arguments { get; init; } = new();
}
