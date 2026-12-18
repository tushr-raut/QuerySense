using System.Collections.Concurrent;
using QuerySenseApp.Application.Agent;

namespace QuerySenseApp.Infrastructure.Memory
{
    /// <summary>
    /// Thread-safe in-memory conversation store that preserves multi-turn chat history per conversationId.
    /// </summary>
    public class InMemoryConversationStore : IConversationMemoryStore
    {
        private sealed class ConversationEntry
        {
            public object SyncRoot { get; } = new();
            public List<AgentChatMessage> Messages { get; } = new();
            public DateTime LastAccessedUtc { get; set; } = DateTime.UtcNow;
        }

        private static readonly TimeSpan Expiration = TimeSpan.FromHours(2);
        private readonly ConcurrentDictionary<string, ConversationEntry> _conversations = new(StringComparer.OrdinalIgnoreCase);

        public IReadOnlyList<AgentChatMessage> GetHistory(string conversationId)
        {
            EvictExpired();

            if (!_conversations.TryGetValue(conversationId, out var entry))
            {
                return Array.Empty<AgentChatMessage>();
            }

            lock (entry.SyncRoot)
            {
                entry.LastAccessedUtc = DateTime.UtcNow;
                return entry.Messages
                    .Select(m => new AgentChatMessage { Role = m.Role, Content = m.Content })
                    .ToList();
            }
        }

        public void AppendTurn(string conversationId, string userMessage, string assistantMessage, int maxMessages = 30)
        {
            EvictExpired();

            var entry = _conversations.GetOrAdd(conversationId, _ => new ConversationEntry());
            lock (entry.SyncRoot)
            {
                entry.LastAccessedUtc = DateTime.UtcNow;
                entry.Messages.Add(new AgentChatMessage { Role = "user", Content = userMessage });
                entry.Messages.Add(new AgentChatMessage { Role = "assistant", Content = assistantMessage });

                if (entry.Messages.Count > maxMessages)
                {
                    entry.Messages.RemoveRange(0, entry.Messages.Count - maxMessages);
                }
            }
        }

        public bool Remove(string conversationId)
        {
            return _conversations.TryRemove(conversationId, out _);
        }

        private void EvictExpired()
        {
            var cutoff = DateTime.UtcNow - Expiration;
            foreach (var pair in _conversations)
            {
                if (pair.Value.LastAccessedUtc < cutoff)
                {
                    _conversations.TryRemove(pair.Key, out _);
                }
            }
        }
    }
}
