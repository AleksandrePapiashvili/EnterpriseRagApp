using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using Microsoft.Extensions.AI;
using DbVector = Pgvector.Vector;

namespace Infrastructure.Services;

public class EmbeddingService : IEmbeddingService
{
    private readonly IEmbeddingGenerator<string, Embedding<float>> _generator;

    public EmbeddingService(IEmbeddingGenerator<string, Embedding<float>> generator)
    {
        _generator = generator;
    }

    public async Task<DbVector> GenerateEmbeddingAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Text cannot be empty for embedding generation.", nameof(text));

        var response = await _generator.GenerateAsync(new[] { text });
        var coordinates = response.First().Vector.ToArray();

        return new DbVector(coordinates);
    }

    public async Task<IReadOnlyList<DbVector>> GenerateEmbeddingsAsync(IReadOnlyList<string> texts)
    {
        if (texts == null || texts.Count == 0)
            return Array.Empty<DbVector>();

        // Batching reduces API roundtrips and optimizes inference speed on the local AI server
        var response = await _generator.GenerateAsync(texts);

        return response.Select(r => new DbVector(r.Vector.ToArray())).ToList();
    }
}