using System;
using System.Collections.Generic;
using System.Text;

namespace AgentAAS.Agents
{
    public class BasicRagAgent : RagAgent
    {
        public override string BuildPrompt(
            string question,
            List<string> context,
            string systemPrompt
            )
        {
            string contextText = string.Join("\n", context);
            return $"{systemPrompt}\n\nContext:\n{contextText}\n\nQuestion: {question}\n\nAnswer:";
        }
    }
}
