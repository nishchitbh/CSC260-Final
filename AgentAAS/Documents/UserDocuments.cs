using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace AgentAAS.Documents
{
    public class UserDocument
    {
        [BsonId]
        public int Id { get; set; }

        public string Username { get; set; } = "";

        public byte[] PasswordHash { get; set; } = [];

        public byte[] Salt { get; set; } = [];

        public string Role { get; set; } = "";

        public int? BusinessId { get; set; }
    }
}
