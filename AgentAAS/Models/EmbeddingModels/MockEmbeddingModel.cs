using System;
using System.Collections.Generic;
using System.Text;
using AgentAAS.Interfaces;
using System.Text.RegularExpressions;

namespace AgentAAS.Models.EmbeddingModels
{
    internal class MockEmbeddingModel: IEmbeddingModel
    {
        private readonly string[] vocabulary =
        {
            "computer", "software", "programming",
            "ai", "machine", "learning",
            "hospital", "doctor", "patient",
            "bank", "money", "finance"
        };

        public int Dimensions => vocabulary.Length;

        public Task<float[]> EmbedAsync(string text)
        {
            string[] words = Regex.Split(
                text.ToLower(), @"\W+"
            );

            float[] vector = new float[Dimensions];

            for (int i = 0; i < Dimensions; i++)
            {
                vector[i] = words.Count(
                    word => word == vocabulary[i]
                );
            }

            return Task.FromResult(vector);
        }
    }
}
