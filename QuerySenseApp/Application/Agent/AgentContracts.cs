namespace QuerySenseApp.Application.Agent
{
    public class AgentQueryRequest
    {
        public string Question { get; set; } = string.Empty;

        /// <summary>
        /// Optional conversation ID to preserve multi-turn context on the server.
        /// </summary>
        public string? ConversationId { get; set; }
    }

    public class AgentChatRequest
    {
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Optional server-side conversation ID. When provided without client history,
        /// conversation context is automatically loaded and updated in memory.
        /// </summary>
        public string? ConversationId { get; set; }

        /// <summary>
        /// Optional client-supplied conversation history.
        /// </summary>
        public List<AgentChatMessage>? History { get; set; }
    }

    public class AgentChatMessage
    {
        public string Role { get; set; } = string.Empty; // "user" or "assistant"
        public string Content { get; set; } = string.Empty;
    }

    public class FunctionCallRecord
    {
        public string PluginName { get; set; } = string.Empty;
        public string FunctionName { get; set; } = string.Empty;
        public Dictionary<string, object?> Arguments { get; set; } = new();
        public object? Result { get; set; }
    }

    public class AgentQueryResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Response { get; set; }
        public string? Question { get; set; }
        public string? ConversationId { get; set; }
        public List<string> FunctionsUsed { get; set; } = new();
        public List<FunctionCallRecord> Data { get; set; } = new();
        public List<AgentStep> Steps { get; set; } = new();
        public bool StepLimitReached { get; set; }
        public string? Provider { get; set; }
        public string? Model { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class KernelFunctionInfo
    {
        public string PluginName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<KernelParameterInfo> Parameters { get; set; } = new();
    }

    public class KernelParameterInfo
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsRequired { get; set; }
        public string? ParameterType { get; set; }
    }

    public class AgentStatusResponse
    {
        public bool IsConfigured { get; set; }
        public string Provider { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string StatusMessage { get; set; } = string.Empty;
        public List<KernelFunctionInfo> AvailableFunctions { get; set; } = new();
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
