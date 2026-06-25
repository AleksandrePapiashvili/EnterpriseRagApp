using Domain.Entities;
using DbVector = Pgvector.Vector;

namespace Application.Common.Interfaces;

public interface IDocumentRepository
{
    Task<Document?> GetByIdAsync(Guid id);
    Task AddAsync(Document document);
    Task UpdateAsync(Document document);

    Task<IReadOnlyList<DocumentChunk>> SearchSimilarChunksAsync(DbVector queryEmbedding, int maxResults);
}
