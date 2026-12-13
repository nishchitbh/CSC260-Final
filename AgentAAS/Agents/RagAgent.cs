using System;
using System.Collections.Generic;
using System.Text;

namespace AgentAAS.Agents
{
    public abstract class RagAgent
    {
        public abstract string BuildPrompt(
            string question,
            List<string> context,
            string systemPrompt
            );
    }
}
