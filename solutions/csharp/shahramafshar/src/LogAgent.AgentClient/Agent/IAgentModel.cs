using LogAgent.Contracts;

namespace LogAgent.AgentClient.Agent;

public interface IAgentModel
{
    Task<AgentDecision> DecideAsync(
        string userMessage,
        IReadOnlyCollection<AvailableTool> tools,
        CancellationToken cancellationToken = default);
}
