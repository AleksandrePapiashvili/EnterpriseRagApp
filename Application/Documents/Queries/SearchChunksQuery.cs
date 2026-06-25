using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using MediatR;

namespace Application.Documents.Queries;

public record SearchChunksQuery(string QueryText, int MaxResults = 3) : IRequest<IReadOnlyList<SearchChunkResponse>>;

public record SearchChunkResponse(string Content, int OrderIndex);

public class SearchChunksQueryHandler : IRequestHandler<SearchChunksQuery, IReadOnlyList<SearchChunkResponse>>
{
    private readonly IDocumentRepository _repository;
    private readonly IEmbeddingService _embeddingService;

    public SearchChunksQueryHandler(IDocumentRepository repository, IEmbeddingService embeddingService)
    {
        _repository = repository;
        _embeddingService = embeddingService;
    }

    public async Task<IReadOnlyList<SearchChunkResponse>> Handle(SearchChunksQuery request, CancellationToken cancellationToken)
    {
        var queryEmbedding = await _embeddingService.GenerateEmbeddingAsync(request.QueryText);
        var similarChunks = await _repository.SearchSimilarChunksAsync(queryEmbedding, request.MaxResults);

        var result = new List<SearchChunkResponse>();
        foreach (var chunk in similarChunks)
        {
            result.Add(new SearchChunkResponse(chunk.Content, chunk.OrderIndex));
        }

        return result;
    }
}