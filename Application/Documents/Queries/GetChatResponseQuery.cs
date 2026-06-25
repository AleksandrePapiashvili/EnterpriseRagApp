using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.Extensions.AI;

namespace Application.Documents.Queries;

public record GetChatResponseQuery(string UserQuestion) : IRequest<string>;

public class GetChatResponseQueryHandler : IRequestHandler<GetChatResponseQuery, string>
{
    private readonly IDocumentRepository _repository;
    private readonly IEmbeddingService _embeddingService;
    private readonly IChatClient _chatClient;

    public GetChatResponseQueryHandler(
        IDocumentRepository repository,
        IEmbeddingService embeddingService,
        IChatClient chatClient)
    {
        _repository = repository;
        _embeddingService = embeddingService;
        _chatClient = chatClient;
    }

    public async Task<string> Handle(GetChatResponseQuery request, CancellationToken cancellationToken)
    {
        var queryEmbedding = await _embeddingService.GenerateEmbeddingAsync(request.UserQuestion);

        var initialChunks = await _repository.SearchSimilarChunksAsync(queryEmbedding, maxResults: 3);

        if (!initialChunks.Any())
        {
            return "I couldn't find any relevant documents in the database to answer your question.";
        }

        var contextBuilder = new StringBuilder();
        foreach (var chunk in initialChunks)
        {
            contextBuilder.AppendLine("--- CHUNK ---");
            contextBuilder.AppendLine(chunk.Content);
        }

        // Establish strict context boundaries to prevent LLM hallucination
        var systemPrompt = $@"
You are a secure, professional enterprise AI assistant. Your goal is to answer the user's question accurately using ONLY the provided document context.

CRITICAL RULES:
1. Rely strictly on the text below. Do not assume, hallucinate, or use external knowledge.
2. If the context does not contain the answer, reply exactly with: 'I am sorry, but the provided documentation does not contain enough information to answer this question.'
3. Keep your answers concise, direct, and factual.

DOCUMENT CONTEXT:
{contextBuilder}";

        var response = await _chatClient.GetResponseAsync(new[]
        {
            new ChatMessage(ChatRole.System, systemPrompt),
            new ChatMessage(ChatRole.User, request.UserQuestion)
        }, cancellationToken: cancellationToken);

        return response.Text ?? "Failed to generate a response.";
    }
}