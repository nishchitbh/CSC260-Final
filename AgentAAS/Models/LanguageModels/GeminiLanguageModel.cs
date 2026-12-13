using System;
using System.Collections.Generic;
using System.Text;

using AgentAAS.Interfaces;
using Google.GenAI;

namespace AgentAAS.Models.LanguageModels
{
    public class GeminiLanguageModel : ILanguageModel
    {
        private readonly Client client;

        public GeminiLanguageModel(Client client)
        {
            this.client = client;
        }

        public async Task<string> GenerateAsync(string prompt)
        {
            var response = await client.Models
                .GenerateContentAsync(
                    model: "gemini-3.8-flash",
                    contents: prompt
                );

            return response.Text
                ?? throw new InvalidOperationException(
                    "Gemini returned no text.");
        }
    }
}