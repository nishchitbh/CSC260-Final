using System;
using System.Collections.Generic;
using System.Text;

namespace AgentAAS.Interfaces
{
    public interface ILanguageModel
    {
        Task<string> GenerateAsync(string prompt);
    }
}
