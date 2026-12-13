using System;
using System.Collections.Generic;
using System.Text;

namespace AgentAAS.Interfaces
{
    public interface IBusinessScopedVectorStore : IVectorStore
    {
        void ConfigureScope(
            int businessId,
            string embeddingModelId)
        {
        }
    }
}
