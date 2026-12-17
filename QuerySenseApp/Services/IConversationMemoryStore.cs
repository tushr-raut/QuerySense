using QuerySenseApp.Models;

namespace QuerySenseApp.Services
{
    public interface IConversationMemoryStore
    {
        IReadOnlyList<AgentChatMessage> GetHistory(string conversationId);
        void AppendTurn(string conversationId, string userMessage, string assistantMessage, int maxMessages = 30);
        bool Remove(string conversationId);
    }
}
