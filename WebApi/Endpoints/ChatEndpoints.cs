using Application.Documents.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;


namespace WebApi.Endpoints;

public static class ChatEndpoints
{
    public static void MapChatEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/chat", async (IMediator mediator, [FromBody] ChatRequest request) =>
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return Results.BadRequest("Message cannot be empty.");
            }

            var query = new GetChatResponseQuery(request.Message);
            var aiResponse = await mediator.Send(query);

            return Results.Ok(new { Response = aiResponse });
        });
    }
}

public record ChatRequest(string Message);