using System;
using System.Collections.Generic;
using System.Text;

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AgentAAS.Documents
{
    public class ComponentSettingsDocument
    {
        [BsonId]
        public string ComponentId { get; set; } = "";

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal PricePerMonth { get; set; }

        public bool IsEnabled { get; set; } = true;
    }
}