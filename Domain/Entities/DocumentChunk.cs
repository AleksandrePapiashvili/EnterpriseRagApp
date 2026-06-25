using System;
using DbVector = Pgvector.Vector;

namespace Domain.Entities;

public class DocumentChunk
{
    public Guid Id { get; private set; }
    public Guid DocumentId { get; private set; }
    public string Content { get; private set; }
    public int OrderIndex { get; private set; }

    public DbVector? Embedding { get; private set; }

    public DocumentChunk(Guid documentId, string content, int orderIndex)
    {
        if (documentId == Guid.Empty)
            throw new ArgumentException("Document ID cannot be empty.", nameof(documentId));

        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Chunk content cannot be empty.", nameof(content));

        if (orderIndex < 0)
            throw new ArgumentException("Order index cannot be negative.", nameof(orderIndex));

        Id = Guid.NewGuid();
        DocumentId = documentId;
        Content = content;
        OrderIndex = orderIndex;
    }

    public void UpdateEmbedding(DbVector embedding)
    {
        Embedding = embedding;
    }
}