using System;
using Application.Common.Configuration;
using Application.Common.Interfaces;
using Application.Common.Services;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Scalar.AspNetCore;
using WebApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        npgsqlOptions => npgsqlOptions.UseVector()
    )
);

builder.Services.Configure<RagSettings>(builder.Configuration.GetSection("RagSettings"));
builder.Services.Configure<AiSettings>(builder.Configuration.GetSection("AiSettings"));

var aiSettings = builder.Configuration.GetSection("AiSettings").Get<AiSettings>()
                 ?? new AiSettings();

// Register Microsoft.Extensions.AI abstractions over the local Ollama instance
builder.Services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(sp =>
    new OllamaEmbeddingGenerator(new Uri(aiSettings.OllamaUrl), aiSettings.EmbeddingModel));

builder.Services.AddSingleton<IChatClient>(sp =>
    new OllamaChatClient(new Uri(aiSettings.OllamaUrl), aiSettings.ChatModel));

builder.Services.AddScoped<IEmbeddingService, EmbeddingService>();
builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<IPdfParser, PdfParser>();
builder.Services.AddScoped<ITextChunker, TextChunker>();

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(IDocumentRepository).Assembly));

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Enterprise RAG Core API")
               .WithTheme(ScalarTheme.DeepSpace)
               .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

app.UseHttpsRedirection();

app.MapDocumentEndpoints();
app.MapChatEndpoints();

app.Run();