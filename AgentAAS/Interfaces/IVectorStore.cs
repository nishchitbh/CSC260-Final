using System;
using System.Collections.Generic;
using System.Text;

namespace AgentAAS.Interfaces
{
    public interface IVectorStore
    {
        void Store(string id, float[] vector, string text);
        List<string> Search(float[] vector, int k);

    }
}
