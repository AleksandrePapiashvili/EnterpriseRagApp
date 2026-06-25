using Application.Common.Interfaces;

namespace Application.Common.Services;

public class TextChunker : ITextChunker
{
    public IReadOnlyList<string> ChunkText(string text, int chunkSize, int chunkOverlap)
    {
        if (string.IsNullOrWhiteSpace(text))
            return Array.Empty<string>();

        if (chunkSize <= 0)
            throw new ArgumentException("Chunk size must be greater than zero.", nameof(chunkSize));

        if (chunkOverlap < 0 || chunkOverlap >= chunkSize)
            throw new ArgumentException("Chunk overlap must be non-negative and less than chunk size.", nameof(chunkOverlap));

        var chunks = new List<string>();
        int textLength = text.Length;
        int start = 0;

        while (start < textLength)
        {
            int previousStart = start;
            int end = Math.Min(start + chunkSize, textLength);

            // Prevent word splitting by snapping to the last whitespace
            if (end < textLength && !char.IsWhiteSpace(text[end]))
            {
                int lastSpace = text.Substring(start, end - start).LastIndexOf(' ');
                if (lastSpace > 0)
                {
                    end = start + lastSpace;
                }
            }

            string chunk = text.Substring(start, end - start).Trim();
            if (!string.IsNullOrEmpty(chunk))
            {
                chunks.Add(chunk);
            }

            start = end - chunkOverlap;

            // Guard against infinite loops on continuous non-whitespace sequences
            if (start <= previousStart)
            {
                start = end;
            }
        }

        return chunks;
    }
}