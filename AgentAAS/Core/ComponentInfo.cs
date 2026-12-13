using System;
using System.Collections.Generic;
using System.Text;

namespace AgentAAS.Core
{
    public enum ComponentKind
    {
        LanguageModel,
        EmbeddingModel,
        VectorStore,
        Agent
    }
    public class ComponentInfo
    {
        public string ComponentId { get; }
        public string DisplayName { get; }
        public ComponentKind Kind { get; }
        public decimal PricePerMonth { get; private set; }
        public bool IsEnabled { get; private set; } = true;
        public Type Implementation { get; }
        
        public ComponentInfo(
            string componentId,
            string displayName,
            ComponentKind kind,
            decimal pricePerMonth,
            Type implementation
            )
        {
            ComponentId = componentId;
            DisplayName = displayName;
            Kind = kind;
            PricePerMonth = pricePerMonth;
            Implementation = implementation;
        }

        public decimal GetPrice()
        {
            return PricePerMonth;
        }
        public void SetPrice(decimal price)
        {
            if (price < 0)
                throw new ArgumentException(
                    "Price cannot be negative.");

            PricePerMonth = price;
        }

        public void SetAvailability(bool enabled)
        {
            IsEnabled = enabled;
        }
    }
}
