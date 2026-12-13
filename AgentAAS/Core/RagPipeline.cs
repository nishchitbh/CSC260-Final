using System;
using System.Collections.Generic;
using System.Text;

using AgentAAS.Interfaces;
using AgentAAS.Agents;
using AgentAAS.Documents;

namespace AgentAAS.Core
{
    public class RagPipeline
    {
        private readonly ILanguageModel llm;
        private readonly IEmbeddingModel embedding;
        private readonly IVectorStore vectorStore;
        private readonly RagAgent agent;
        private readonly DocumentProcessor processor;
        private readonly RagConfiguration config;

        public RagPipeline(
            ILanguageModel llm,
            IEmbeddingModel embedding,
            IVectorStore vectorStore,
            RagAgent agent,
            DocumentProcessor processor,
            RagConfiguration config)
        {
            this.llm = llm;
            this.embedding = embedding;
            this.vectorStore = vectorStore;
            this.agent = agent;
            this.processor = processor;
            this.config = config;
        }

        public async Task InitializeAsync()
        {
            await vectorStore.InitializeAsync(
                embedding.Dimensions
            );
        }

        public async Task UploadDocumentAsync(string filePath)
        {
            string text = await processor.ExtractTextAsync(filePath);
            Console.WriteLine($"Extracted {text.Length} characters from document."); 

            if (string.IsNullOrWhiteSpace(text))
                throw new InvalidOperationException(
                    "No extractable text found in the document.");

            var chunks = processor.SplitIntoChunks(text);
            Console.WriteLine($"Split document into {chunks.Count} chunks.");
            int count = 0;

            foreach (string chunk in chunks)
            {
                float[] vector = await embedding.EmbedDocumentAsync(chunk);

                await vectorStore.StoreAsync(
                    Guid.NewGuid().ToString(),
                    vector,
                    chunk
                );
                Console.WriteLine($"Stored chunk: {++count}/{chunks.Count}");
            }
        }

        public async Task<string> AskQuestionAsync(
    string question)
        {
            // 1. Produce a standalone retrieval query
            string searchQuery = await agent.RewriteQueryAsync(
                question,
                llm
            );

            Console.WriteLine(
                $"[DEBUG] Search query: {searchQuery}");
            float[] vector = await embedding.EmbedQueryAsync(
                searchQuery
            );
            List<string> context = await vectorStore.SearchAsync(
                vector,
                config.TopK
            );
            string prompt = agent.BuildPrompt(
                question,
                context,
                config.SystemPrompt
            );
            string answer = await llm.GenerateAsync(prompt);
            agent.Remember(question, answer);

            return answer;
        }
    }
}