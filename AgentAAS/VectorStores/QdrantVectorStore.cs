using System;
using System.Collections.Generic;
using System.Text;

using AgentAAS.Interfaces;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace AgentAAS.VectorStores
{
    public class QdrantVectorStore : IBusinessScopedVectorStore
    {
        private readonly QdrantClient client;

        private string? collectionName;
        private int dimensions;

        public QdrantVectorStore(QdrantClient client)
        {
            this.client = client;
        }

        public void ConfigureScope(
            int businessId,
            string embeddingModelId)
        {
            if (collectionName != null)
                throw new InvalidOperationException(
                    "Vector store scope already configured.");

            collectionName =
                $"business_{businessId}_{embeddingModelId}";
        }

        public async Task InitializeAsync(int dimensions)
        {
            if (collectionName == null)
                throw new InvalidOperationException(
                    "Collection scope not configured.");

            if (dimensions <= 0)
                throw new ArgumentException(
                    "Invalid embedding dimensions.");

            bool exists = await client.CollectionExistsAsync(
                collectionName
            );

            if (!exists)
            {
                await client.CreateCollectionAsync(
                    collectionName,
                    new VectorParams
                    {
                        Size = (ulong)dimensions,
                        Distance = Distance.Cosine
                    }
                );
            }

            this.dimensions = dimensions;
        }

        public async Task StoreAsync(
            string id,
            float[] vector,
            string text)
        {
            ValidateVector(vector);

            var point = new PointStruct
            {
                Id = new PointId
                {
                    Uuid = Guid.Parse(id).ToString()
                },

                Vectors = vector,

                Payload =
                {
                    ["text"] = text
                }
            };

            await client.UpsertAsync(
                collectionName!,
                new[] { point },
                wait: true
            );
        }

        public async Task<List<string>> SearchAsync(
            float[] vector,
            int k)
        {
            ValidateVector(vector);

            if (k <= 0)
                throw new ArgumentException(
                    "Top K must be positive.");

            var results = await client.QueryAsync(
                collectionName: collectionName!,
                query: vector,
                limit: (ulong)k,
                payloadSelector: true
            );

            return results
                .Where(p => p.Payload.ContainsKey("text"))
                .Select(p => p.Payload["text"].StringValue)
                .ToList();
        }

        private void ValidateVector(float[] vector)
        {
            if (collectionName == null || dimensions == 0)
                throw new InvalidOperationException(
                    "Vector store not initialized.");

            if (vector.Length != dimensions)
                throw new ArgumentException(
                    "Invalid vector dimensions.");
        }
    }
}