using LogAgent.Contracts;

namespace LogAgent.AgentClient.Agent;

public sealed class AgentDecision
{
    public ToolCall? ToolCall { get; init; }
    public string? FinalAnswer { get; init; }
}
