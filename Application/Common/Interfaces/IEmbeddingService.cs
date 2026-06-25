using DbVector = Pgvector.Vector;

namespace Application.Common.Interfaces;

public interface IEmbeddingService
{
    Task<DbVector> GenerateEmbeddingAsync(string text);
    Task<IReadOnlyList<DbVector>> GenerateEmbeddingsAsync(IReadOnlyList<string> texts);
}