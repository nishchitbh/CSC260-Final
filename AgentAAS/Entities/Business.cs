using System;
using System.Collections.Generic;
using System.Text;

namespace AgentAAS.Entities
{
    public class Business
    {
        public int Id { get; }
        public string Name { get; }
        public Business(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
