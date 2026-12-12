using System;
using System.Collections.Generic;
using System.Text;

namespace AgentAAS.Interfaces
{
    public interface IEmbeddingModel
    {
        int Dimensions { get; }

        Task<float[]> EmbedAsync(string text);
    }
}
