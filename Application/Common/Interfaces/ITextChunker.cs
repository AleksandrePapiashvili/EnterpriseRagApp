namespace Application.Common.Interfaces;

public interface ITextChunker
{
    IReadOnlyList<string> ChunkText(string text, int chunkSize, int chunkOverlap);
}