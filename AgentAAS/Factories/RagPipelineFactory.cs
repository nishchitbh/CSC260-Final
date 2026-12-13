using System;
using System.Collections.Generic;
using System.Text;

using AgentAAS.Core;
using AgentAAS.Entities;
using AgentAAS.Interfaces;
using AgentAAS.Agents;
using AgentAAS.Documents;
using Microsoft.Extensions.DependencyInjection;

namespace AgentAAS.Factories
{
    public class RagPipelineFactory
    {
        private readonly ComponentCatalog catalog;
        private readonly IServiceProvider services;

        private readonly Dictionary<
            (int BusinessId, string EmbeddingId, string StoreId),
            IVectorStore> vectorStores = new();

        public RagPipelineFactory(
            ComponentCatalog catalog,
            IServiceProvider services)
        {
            this.catalog = catalog;
            this.services = services;
        }

        private T Resolve<T>(
            string componentId,
            ComponentKind kind) where T : class
        {
            ComponentInfo info = catalog.GetById(componentId);

            if (info.Kind != kind ||
                !typeof(T).IsAssignableFrom(info.Implementation))
            {
                throw new InvalidOperationException(
                    $"Invalid component: {componentId}");
            }

            return (T)ActivatorUtilities.CreateInstance(
                services,
                info.Implementation
            );
        }

        public async Task<RagPipeline> CreateAsync(Business business)
        {
            RagConfiguration config = business.Configuration
                ?? throw new InvalidOperationException(
                    "Business has not configured an agent.");

            var llm = Resolve<ILanguageModel>(
                config.LlmChoice,
                ComponentKind.LanguageModel
            );

            var embedding = Resolve<IEmbeddingModel>(
                config.EmbeddingChoice,
                ComponentKind.EmbeddingModel
            );

            var agent = Resolve<RagAgent>(
                config.AgentChoice,
                ComponentKind.Agent
            );

            var storeKey = (
                business.Id,
                config.EmbeddingChoice,
                config.VectorStoreChoice
            );

            if (!vectorStores.TryGetValue(storeKey, out var store))
            {
                store = Resolve<IVectorStore>(
                    config.VectorStoreChoice,
                    ComponentKind.VectorStore
                );

                // Configure persistent business-specific storage
                if (store is IBusinessScopedVectorStore scopedStore)
                {
                    scopedStore.ConfigureScope(
                        business.Id,
                        config.EmbeddingChoice
                    );
                }

                await store.InitializeAsync(embedding.Dimensions);

                vectorStores.Add(storeKey, store);
            }

            var processor = services
                .GetRequiredService<DocumentProcessor>();

            return new RagPipeline(
                llm,
                embedding,
                store,
                agent,
                processor,
                config
            );
        }
    }
}