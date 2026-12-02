using System;
using System.Collections.Generic;
using System.Text;

namespace AgentAAS.Interfaces
{
    public interface ILanguageModel
    {
        string Generate(string prompt);
    }
}
