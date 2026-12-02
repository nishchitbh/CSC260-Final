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

        public float[] Embed(string text)
        {
            string[] words = Regex.Split(
                text.ToLower(), @"\W+"
            );

            float[] vector = new float[vocabulary.Length];

            for (int i = 0; i < vocabulary.Length; i++)
            {
                vector[i] = words.Count(
                    word => word == vocabulary[i]
                );
            }

            return vector;
        }
    }
}
