using System;
using Application.Documents.Commands;
using Application.Documents.Queries;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace WebApi.Endpoints;

public static class DocumentEndpoints
{
    public static void MapDocumentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/documents");

        group.MapPost("/upload", async (IMediator mediator, IFormFile file) =>
        {
            if (file == null || file.Length == 0)
            {
                return Results.BadRequest("No file was uploaded.");
            }

            if (!file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                return Results.BadRequest("Only PDF documents are supported.");
            }

            using var stream = file.OpenReadStream();
            var command = new UploadDocumentCommand(file.FileName, stream);
            var documentId = await mediator.Send(command);

            return Results.Ok(new { DocumentId = documentId });
        })
        .DisableAntiforgery(); // Disabled to allow raw multipart/form-data uploads from external API testing tools

        group.MapGet("/search", async (IMediator mediator, [FromQuery] string query, [FromQuery] int? limit) =>
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return Results.BadRequest("Query parameter cannot be empty.");
            }

            var maxResults = limit ?? 3;
            var searchQuery = new SearchChunksQuery(query, maxResults);
            var results = await mediator.Send(searchQuery);

            return Results.Ok(results);
        });
    }
}