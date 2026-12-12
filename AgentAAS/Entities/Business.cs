using AgentAAS.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace AgentAAS.Entities
{
    public class Business
    {
        public int Id { get; }
        public string Name { get; }
        public RagConfiguration? Configuration
        {
            get; 
            private set;
        }
        public Business(int id, string name, RagConfiguration? configuration = null)
        {
            Id = id;
            Name = name;
            Configuration = configuration;
        }
        public void Configure(RagConfiguration config)
        {
            Configuration = config;
        }
    }
}
