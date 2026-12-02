using System;
using System.Collections.Generic;
using System.Text;

namespace AgentAAS.Interfaces
{
    public interface IEmbeddingModel
    {
        float[] Embed(string text);
    }
}
