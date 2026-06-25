namespace Application.Common.Configuration;

public class RagSettings
{
    public int ChunkSize { get; set; } = 1000;
    public int ChunkOverlap { get; set; } = 200;
}