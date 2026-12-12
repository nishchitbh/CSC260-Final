using System;
using System.Collections.Generic;
using System.Text;
using AgentAAS.Interfaces;

namespace AgentAAS.VectorStores
{
    internal class MockVectorStore : IVectorStore
    {
        private readonly Dictionary<string,
            (float[] Vector, string Text)> documents = new();
        private int dimensions;
        public Task InitializeAsync(int dimensions)
        {
            if (dimensions <= 0)
                throw new ArgumentException("Invalid dimensions");

            if (this.dimensions != 0 &&
                this.dimensions != dimensions)
                throw new InvalidOperationException(
                    "Incompatible embedding dimensions"
                );
            this.dimensions = dimensions;
            return Task.CompletedTask;
        }
        public Task StoreAsync(
            string id,
            float[] vector,
            string text)
        {
            ValidateVector(vector);

            documents[id] = (vector, text);

            return Task.CompletedTask;
        }
        public Task<List<string>> SearchAsync(
            float[] vector, int k)
        {
            ValidateVector(vector);

            var results = documents.Values
                .Select(doc => new
                {
                    doc.Text,
                    Score = Similarity(vector, doc.Vector)
                })
                .Where(doc => doc.Score > 0)
                .OrderByDescending(doc => doc.Score)
                .Take(k)
                .Select(doc => doc.Text)
                .ToList();

            return Task.FromResult(results);
        }
        private void ValidateVector(float[] vector)
        {
            if (dimensions == 0 ||
                vector.Length != dimensions)
            {
                throw new ArgumentException(
                    "Invalid vector dimensions"
                );
            }
        }
        private float Similarity(float[] a, float[] b)
        {
            float score = 0;
            for (int i = 0; i < a.Length; i++)
            {
                score += a[i] * b[i];
            }
            return score;
        }
    }
}
