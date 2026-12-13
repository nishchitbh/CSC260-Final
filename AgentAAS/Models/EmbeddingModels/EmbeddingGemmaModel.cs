using System;
using System.Collections.Generic;
using System.Text;

using AgentAAS.Interfaces;
using OllamaSharp;
using Microsoft.Extensions.DependencyInjection;

namespace AgentAAS.Models.EmbeddingModels
{
    public class EmbeddingGemmaModel : IEmbeddingModel
    {
        private readonly OllamaApiClient client;

        public int Dimensions => 768;

        public EmbeddingGemmaModel(
            [FromKeyedServices("embeddinggemma-2")]
            OllamaApiClient client)
        {
            this.client = client;
        }

        public async Task<float[]> EmbedAsync(string text)
        {
            var response = await client.EmbedAsync(text);

            float[] vector = response.Embeddings[0];

            if (vector.Length != Dimensions)
                throw new InvalidOperationException(
                    "Unexpected embedding dimensions.");

            return vector;
        }

        public Task<float[]> EmbedDocumentAsync(string text)
        {
            return EmbedAsync($"title: none | text: {text}");
        }

        public Task<float[]> EmbedQueryAsync(string text)
        {
            return EmbedAsync(
                $"task: question answering | query: {text}"
            );
        }
    }
}