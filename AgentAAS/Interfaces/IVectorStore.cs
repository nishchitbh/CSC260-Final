using System;
using System.Collections.Generic;
using System.Text;

namespace AgentAAS.Interfaces
{
    public interface IVectorStore
    {
        Task InitializeAsync(int dimensions);
        Task StoreAsync(
            string id,
            float[] vector,
            string text
        );
        Task<List<string>> SearchAsync(
            float[] vector,
            int k
        );

    }
}
