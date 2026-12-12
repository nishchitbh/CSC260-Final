using AgentAAS.Core;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace AgentAAS.Documents
{
    public class BusinessDocument
    {
        [BsonId]
        public int Id { get; set; }

        public string Name { get; set; } = "";
        public RagConfiguration? Configuration { get; set; }
    }
}
