using System;
using System.Collections.Generic;
using System.Text;

namespace AgentAAS.Core
{
    public class ComponentCatalog
    {
        private readonly Dictionary<string, ComponentInfo> components = new();
        public ComponentInfo Register(ComponentInfo info)
        {
            components.Add(info.ComponentId, info);
            return info;
        }
        public List<ComponentInfo> GetOptions(ComponentKind kind)
        {
            return components.Values
                .Where(c => c.Kind == kind && c.IsEnabled)
                .ToList();
        }
        public ComponentInfo GetById(string id)
        {
            return components[id];
        }
        public decimal GetPrice(string id)
        {
            return GetById(id).GetPrice();
        }
        public List<ComponentInfo> GetAll()
        {
            return components.Values.ToList();
        }
    }

}
