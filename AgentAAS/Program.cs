using AgentAAS.Agents;
using AgentAAS.Core;
using AgentAAS.Database;
using AgentAAS.Documents;
using AgentAAS.Models.EmbeddingModels;
using AgentAAS.Models.LanguageModels;
using AgentAAS.Repositories;
using AgentAAS.Services;
using AgentAAS.UI;
using AgentAAS.VectorStores;
using AgentAAS.Factories;
using AgentAAS.Documents;
using Microsoft.Extensions.DependencyInjection;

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

ServiceCollection services = new();

services.AddSingleton<DocumentProcessor>();

using var serviceProvider =
    services.BuildServiceProvider();

RagPipelineFactory pipelineFactory = new(
    catalog,
    serviceProvider
);


ConsoleUI ui = new ConsoleUI(auth, businessRepo, catalog, pipelineFactory);

await ui.RunAsync();