# Enterprise Local RAG Core API (.NET 10)



A high-performance enterprise-grade Retrieval-Augmented Generation (RAG) backend engine designed for secure, local semantic document search and AI-powered question answering. The entire architecture runs completely on-premise inside isolated environments, guaranteeing corporate data privacy with zero external cloud API dependencies.



## 🏗️ Architecture & Tech Stack



The system is built strictly adhering to **Clean Architecture** principles, maintaining a clear separation of concerns, boundaries, and dependency inversion. It leverages the **CQRS** (Command Query Responsibility Segregation) pattern for decoupled data mutations and reads.



*   **Runtime:** .NET 10 

*   **API Layer:** Minimal APIs + **Scalar API Reference** (Modern and clean Swagger/OpenAPI alternative)

*   **Application Layer:** MediatR (CQRS pipeline), FluentValidation, `Microsoft.Extensions.AI` (Microsoft's standard enterprise AI abstractions)

*   **Infrastructure Layer:** Entity Framework Core 10, Npgsql, **PdfPig** (High-precision native PDF structural parsing)

*   **Database:** PostgreSQL 17 + **pgvector extension** (Vector space database storing high-dimensional embeddings with Cosine Distance metrics)

*   **Local AI Engine:** Ollama running in an isolated Docker container

    *   *Embedding Model:* `all-minilm` (384 dimensions)

    *   *LLM Generation Model:* `llama3` (8B parameters) / fully supports lightweight alternatives like `smollm`



---



## 🛠️ Production-Ready Core Features



1.  **Rich Domain Model:** Business validation rules, processing states, and document chunk associations are fully encapsulated within the `Document` and `DocumentChunk` aggregate roots, avoiding an anemic domain model.

2.  **Robust Sliding Window Chunking:** A custom text splitting engine (`TextChunker`) with configurable `ChunkSize` and `ChunkOverlap`. It contains an advanced fallback safety valve that prevents thread deadlocks when encountering continuous non-whitespace strings (e.g., massive links, base64 blobs, or data tables).

3.  **Enterprise Batching pipeline:** To mitigate CPU/GPU bottlenecks in on-premise environments, document chunk vectorization is grouped into sequential batches of 20. This prevents gateway timeouts and keeps the local Ollama API stable under heavy loads.

4.  **Strict Context Guardrails:** Hardcoded system safety prompts enforce strict boundaries for the LLM. If the PostgreSQL vector search yields low-relevance context, the model safely drops the request rather than hallucinating false data.

5.  **Strongly-Typed Configuration:** RAG and AI runtime parameters are extracted out of the application code into `appsettings.json` and parsed safely at startup using the `IOptions<T>` pattern.



---



## 🚀 Quick Start (Local Deployment)



### Prerequisites

*   **Docker Desktop** installed and running.

*   **.NET 10 SDK** installed locally.



### 1. Spin up Infrastructure in Docker

Deploy the vector database and the local AI processing engine via terminal:



```bash

# Spin up PostgreSQL with pgvector extension enabled

docker run --name enterprise-pgvector -e POSTGRES_PASSWORD=your_password -p 5432:5432 -d pgvector/pgvector:pg17



# Spin up standalone local Ollama AI Server

docker run -d -v ollama:/root/.ollama -p 11434:11434 --name enterprise-ollama ollama/ollama

```



### 2. Pull AI Models into Ollama

Inject the required models into your local AI instance using the following terminal commands:



```bash

# Pull the lightweight embedding model for mapping semantic text meanings

docker exec -it enterprise-ollama ollama pull all-minilm



# Pull the large language model for synthesizing text answers

docker exec -it enterprise-ollama ollama pull llama3

```

> Note: If you are short on disk space or testing on a machine without a dedicated GPU, replace llama3 (~4.7 GB) in your appsettings.json with the ultra-lightweight smollm (~600 MB) model and download it using ollama pull smollm. 

Please note that language reasoning skills will be slightly reduced.



### 3. Apply DB Schema & Run the App

Run the following commands in your terminal to securely configure your local database credentials, initialize the EF Core schema, and boot up the system:



```bash

# Install Entity Framework Core CLI tools globally (if not already installed)

dotnet tool install --global dotnet-ef



# Set your local database password securely using .NET Secret Manager (Run inside the WebApi project folder)

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=EnterpriseRagDb;Username=postgres;Password=your_password" --project WebApi



# Apply Entity Framework migrations and build the database schema

dotnet ef database update --project Infrastructure --startup-project WebApi



# Run the Web API backend server

dotnet run --project WebApi

```



## 💻 Testing via Scalar API Reference



Once the application boots up, open your browser and navigate to the interactive API suite:

👉 `https://localhost:7161/scalar/v1` *(Note: Double-check your exact SSL port in the console output if needed)*



You can perform a full End-to-End system verification using these endpoints:



* **Ingest data (`POST /api/documents/upload`):** Upload any PDF manual, book, or internal guide. The pipeline extracts raw text, splits it safely using the optimized sliding-window chunker, converts chunks into vector embeddings via Ollama, and populates the PostgreSQL database.

* **Semantic Search (`GET /api/documents/search`):** Test pure vector math. Enter a cross-lingual query (e.g., search in English or Russian over a Czech book text). The database will instantly extract the top 3 most relevant textual nodes using Cosine Similarity metrics.

* **RAG Chat (`POST /api/chat`):** Talk directly to your document. The system will automatically construct a secure prompt containing your question and the exact context chunks fetched from the database, delivering an accurate synthesized answer or gracefully refusing if the fact does not exist in the source material. 

