using System;
using System.Collections.Generic;
using System.Text;

namespace AgentAAS.Core
{
    public class RagConfiguration
    {
        public string LlmChoice { get; set; } = "";
        public string EmbeddingChoice { get; set; } = "";
        public string VectorStoreChoice { get; set; } = "";
        public string AgentChoice { get; set; } = "";
        public int TopK { get; set; } = 5;
        public string SystemPrompt { get; set; } = "";
    }
}
