namespace Application.Common.Configuration;

public class AiSettings
{
    public string OllamaUrl { get; set; } = "http://localhost:11434";
    public string EmbeddingModel { get; set; } = "all-minilm";
    public string ChatModel { get; set; } = "llama3";
}