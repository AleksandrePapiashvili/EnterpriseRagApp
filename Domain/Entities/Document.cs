using System;
using System.Collections.Generic;
using Domain.Enums;
using DbVector = Pgvector.Vector;

namespace Domain.Entities;

public class Document
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string? Content { get; private set; }
    public DocumentStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private readonly List<DocumentChunk> _chunks = new();
    public IReadOnlyCollection<DocumentChunk> Chunks => _chunks.AsReadOnly();

    public Document(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Document name cannot be empty.", nameof(name));

        Id = Guid.NewGuid();
        Name = name;
        Status = DocumentStatus.Uploaded;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateParsedContent(string parsedContent)
    {
        Content = parsedContent;
        Status = DocumentStatus.Ready;
    }

    public void MarkAsFailed()
    {
        Status = DocumentStatus.Error;
    }

    public void AddChunk(string chunkContent, int orderIndex, DbVector embedding)
    {
        var chunk = new DocumentChunk(this.Id, chunkContent, orderIndex);
        chunk.UpdateEmbedding(embedding);
        _chunks.Add(chunk);
    }
}