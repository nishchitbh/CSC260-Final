using System;
using System.Collections.Generic;
using System.Text;

using AgentAAS.Interfaces;

namespace AgentAAS.Agents
{
    public abstract class RagAgent
    {
        public abstract string BuildPrompt(
            string question,
            List<string> context,
            string systemPrompt
        );

        public virtual Task<string> RewriteQueryAsync(
            string question,
            ILanguageModel llm)
        {
            return Task.FromResult(question);
        }

        public virtual void Remember(
            string question,
            string answer)
        {
        }
    }
}