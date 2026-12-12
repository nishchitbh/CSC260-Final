using System;
using System.Collections.Generic;
using System.Text;
using AgentAAS.Interfaces;

namespace AgentAAS.Models.LanguageModels
{
    internal class MockLanguageModel: ILanguageModel
    {
        public Task<string> GenerateAsync(string prompt)
        {
            return Task.FromResult(
                $"Mock response for prompt: {prompt}"
            );
        }
    }
}
