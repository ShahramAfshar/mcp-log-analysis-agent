namespace LogAgent.Contracts;




public sealed class AvailableTool
{
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyDictionary<string, string> Parameters { get; init; }
}
