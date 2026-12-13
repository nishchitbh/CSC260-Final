using AgentAAS.Agents;
using AgentAAS.Core;
using AgentAAS.Database;
using AgentAAS.Documents;
using AgentAAS.Factories;
using AgentAAS.Models.EmbeddingModels;
using AgentAAS.Models.LanguageModels;
using AgentAAS.Repositories;
using AgentAAS.Services;
using AgentAAS.UI;
using AgentAAS.VectorStores;
using Google.GenAI;
using Microsoft.Extensions.DependencyInjection;
using OllamaSharp;
using Qdrant.Client;

MongoDbContext context = new MongoDbContext(
    "mongodb://127.0.0.1:27017",
    "AgentAAS"
);

BusinessRepository businessRepo = new BusinessRepository(context);

UserRepository userRepo = new UserRepository(
    context,
    businessRepo.GetById
);

AuthenticationService auth = new AuthenticationService(
    userRepo,
    businessRepo
);

ComponentCatalog catalog = new();

catalog.Register(new ComponentInfo(
    "mock-llm",
    "Mock Language Model",
    ComponentKind.LanguageModel,
    0m,
    typeof(MockLanguageModel)
));

catalog.Register(new ComponentInfo(
    "mock-embedding",
    "Mock Embedding Model",
    ComponentKind.EmbeddingModel,
    0m,
    typeof(MockEmbeddingModel)
));

catalog.Register(new ComponentInfo(
    "mock-vectorstore",
    "Mock Vector Store",
    ComponentKind.VectorStore,
    0m,
    typeof(MockVectorStore)
));
catalog.Register(new ComponentInfo(
    "basic-rag",
    "Basic RAG Agent",
    ComponentKind.Agent,
    0m,
    typeof(BasicRagAgent)
));

catalog.Register(new ComponentInfo(
    "conversational-rag",
    "Conversational RAG Agent",
    ComponentKind.Agent,
    5m,
    typeof(ConversationalRagAgent)
));

catalog.Register(new ComponentInfo(
    "embeddinggemma-2",
    "Google EmbeddingGemma 2 (740M)",
    ComponentKind.EmbeddingModel,
    11m,
    typeof(EmbeddingGemmaModel)
));

catalog.Register(new ComponentInfo(
    "gemini-flash",
    "Google Gemini 3.8 Flash",
    ComponentKind.LanguageModel,
    23m,
    typeof(GeminiLanguageModel)
));

catalog.Register(new ComponentInfo(
    "qdrant",
    "Qdrant Vector Database",
    ComponentKind.VectorStore,
    10m,
    typeof(QdrantVectorStore)
));

ComponentSettingsRepository componentSettingsRepo = new(context);

var savedSettings = componentSettingsRepo.GetAll()
    .ToDictionary(s => s.ComponentId);

foreach (var component in catalog.GetAll())
{
    if (savedSettings.TryGetValue(
        component.ComponentId, out var settings))
    {
        component.SetPrice(settings.PricePerMonth);
        component.SetAvailability(settings.IsEnabled);
    }
}

ServiceCollection services = new();

services.AddSingleton<DocumentProcessor>();

services.AddSingleton<QdrantClient>(_ =>
    new QdrantClient("localhost", 6334)
);

services.AddKeyedSingleton<OllamaApiClient>(
    "embeddinggemma-2",
    (_, _) => new OllamaApiClient(
        "http://localhost:11434",
        "embeddinggemma-2:latest"
    )
);

services.AddSingleton<Google.GenAI.Client>(_ =>
{
    string apiKey = Environment.GetEnvironmentVariable(
        "GEMINI_API_KEY"
    ) ?? throw new InvalidOperationException(
        "GEMINI_API_KEY is not configured.");

    return new Google.GenAI.Client(apiKey: apiKey);
});

using var serviceProvider =
    services.BuildServiceProvider();


RagPipelineFactory pipelineFactory = new(
    catalog,
    serviceProvider
);

ConsoleUI ui = new ConsoleUI(
    auth,
    businessRepo,
    catalog,
    pipelineFactory,
    componentSettingsRepo
);

await ui.RunAsync();