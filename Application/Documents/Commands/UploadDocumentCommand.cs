using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Configuration;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.Extensions.Options;

namespace Application.Documents.Commands;

public record UploadDocumentCommand(string FileName, Stream FileStream) : IRequest<Guid>;

public class UploadDocumentCommandHandler : IRequestHandler<UploadDocumentCommand, Guid>
{
    private readonly IDocumentRepository _repository;
    private readonly IPdfParser _pdfParser;
    private readonly ITextChunker _textChunker;
    private readonly IEmbeddingService _embeddingService;
    private readonly RagSettings _ragSettings;

    public UploadDocumentCommandHandler(
        IDocumentRepository repository,
        IPdfParser pdfParser,
        ITextChunker textChunker,
        IEmbeddingService embeddingService,
        IOptions<RagSettings> ragSettings)
    {
        _repository = repository;
        _pdfParser = pdfParser;
        _textChunker = textChunker;
        _embeddingService = embeddingService;
        _ragSettings = ragSettings.Value;
    }

    public async Task<Guid> Handle(UploadDocumentCommand request, CancellationToken cancellationToken)
    {
        var document = new Document(request.FileName);

        try
        {
            var rawText = await _pdfParser.ExtractTextAsync(request.FileStream);
            document.UpdateParsedContent(rawText);

            var textChunks = _textChunker.ChunkText(rawText, _ragSettings.ChunkSize, _ragSettings.ChunkOverlap);

            // Batching prevents local LLM API timeouts and memory bottlenecks during ingestion
            int batchSize = 20;
            var embeddings = new List<Pgvector.Vector>();

            for (int i = 0; i < textChunks.Count; i += batchSize)
            {
                var batch = textChunks.Skip(i).Take(batchSize).ToList();
                var batchEmbeddings = await _embeddingService.GenerateEmbeddingsAsync(batch);
                embeddings.AddRange(batchEmbeddings);

                System.Diagnostics.Debug.WriteLine($"[RAG Indexer] Vectorized {embeddings.Count}/{textChunks.Count} chunks...");
            }

            for (int i = 0; i < textChunks.Count; i++)
            {
                document.AddChunk(textChunks[i], i, embeddings[i]);
            }
        }
        catch (Exception)
        {
            document.MarkAsFailed();
            await _repository.AddAsync(document);
            throw;
        }

        await _repository.AddAsync(document);

        return document.Id;
    }
}