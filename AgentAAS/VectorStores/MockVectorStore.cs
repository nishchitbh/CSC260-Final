using System;
using System.Collections.Generic;
using System.Text;
using AgentAAS.Interfaces;

namespace AgentAAS.VectorStores
{
    internal class MockVectorStore: IVectorStore
    {
        private readonly Dictionary<string,
        (float[] Vector, string Text)> documents = new();

        public void Store(string id, float[] vector, string text)
        {
            documents[id] = (vector, text);
        }

        public List<string> Search(float[] vector, int k)
        {
            return documents.Values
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
