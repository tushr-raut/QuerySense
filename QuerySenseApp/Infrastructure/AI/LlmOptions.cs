namespace QuerySenseApp.Infrastructure.AI
{
    public class LlmOptions
    {
        public const string SectionName = "Llm";

        /// <summary>
        /// Active LLM provider: "OpenAI", "AzureOpenAI", or "Ollama".
        /// </summary>
        public string Provider { get; set; } = "OpenAI";

        public double Temperature { get; set; } = 0.3;

        public double TopP { get; set; } = 0.9;

        public int MaxTokens { get; set; } = 1500;

        /// <summary>
        /// Optional custom system prompt override for the case management agent.
        /// </summary>
        public string? SystemPrompt { get; set; }

        public OpenAiSettings OpenAI { get; set; } = new();

        public AzureOpenAiSettings AzureOpenAI { get; set; } = new();

        public OllamaSettings Ollama { get; set; } = new();

        public string GetActiveModel() => Provider.Trim().ToLowerInvariant() switch
        {
            "azureopenai" => AzureOpenAI.DeploymentName,
            "ollama" => Ollama.ModelId,
            _ => OpenAI.ModelId
        };

        public bool IsConfigured(out string? reason)
        {
            var provider = Provider.Trim().ToLowerInvariant();
            switch (provider)
            {
                case "openai":
                    if (string.IsNullOrWhiteSpace(OpenAI.ApiKey))
                    {
                        reason = "OpenAI API key is not configured. Set 'Llm:OpenAI:ApiKey' via dotnet user-secrets, environment variables (Llm__OpenAI__ApiKey or OPENAI_API_KEY), or appsettings.json.";
                        return false;
                    }
                    if (string.IsNullOrWhiteSpace(OpenAI.ModelId))
                    {
                        reason = "OpenAI model ID is not configured. Set 'Llm:OpenAI:ModelId' (for example, 'gpt-4o-mini').";
                        return false;
                    }
                    reason = null;
                    return true;

                case "azureopenai":
                    if (string.IsNullOrWhiteSpace(AzureOpenAI.Endpoint) ||
                        string.IsNullOrWhiteSpace(AzureOpenAI.DeploymentName) ||
                        string.IsNullOrWhiteSpace(AzureOpenAI.ApiKey))
                    {
                        reason = "Azure OpenAI is not fully configured. Set 'Llm:AzureOpenAI:Endpoint', 'Llm:AzureOpenAI:DeploymentName', and 'Llm:AzureOpenAI:ApiKey'.";
                        return false;
                    }
                    reason = null;
                    return true;

                case "ollama":
                    if (string.IsNullOrWhiteSpace(Ollama.Endpoint) ||
                        string.IsNullOrWhiteSpace(Ollama.ModelId))
                    {
                        reason = "Ollama is not fully configured. Set 'Llm:Ollama:Endpoint' (for example, 'http://localhost:11434/v1') and 'Llm:Ollama:ModelId'.";
                        return false;
                    }
                    reason = null;
                    return true;

                default:
                    reason = $"Unsupported LLM provider '{Provider}'. Supported values are 'OpenAI', 'AzureOpenAI', and 'Ollama'.";
                    return false;
            }
        }
    }

    public class OpenAiSettings
    {
        public string ModelId { get; set; } = "gpt-4o-mini";
        public string? ApiKey { get; set; }
        public string? OrganizationId { get; set; }
    }

    public class AzureOpenAiSettings
    {
        public string? Endpoint { get; set; }
        public string DeploymentName { get; set; } = "gpt-4o";
        public string? ApiKey { get; set; }
        public string? ApiVersion { get; set; }
    }

    public class OllamaSettings
    {
        public string Endpoint { get; set; } = "http://localhost:11434/v1";
        public string ModelId { get; set; } = "llama3.1";
        public string ApiKey { get; set; } = "ollama";
    }
}
