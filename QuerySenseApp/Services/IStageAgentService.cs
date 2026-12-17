using QuerySenseApp.Models;

namespace QuerySenseApp.Services
{
    public interface IStageAgentService
    {
        Task<AgentQueryResponse> AskAsync(string question, string? conversationId = null, CancellationToken cancellationToken = default);
        Task<AgentQueryResponse> ChatAsync(AgentChatRequest request, CancellationToken cancellationToken = default);
        Task<AgentQueryResponse> RunAgentAsync(string goal, CancellationToken cancellationToken = default);
        Task<AgentQueryResponse> GetSummaryAsync(CancellationToken cancellationToken = default);
        AgentStatusResponse GetStatus();
        bool ClearConversation(string conversationId);
    }
}
