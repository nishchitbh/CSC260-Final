using System;
using System.Collections.Generic;
using System.Text;

using AgentAAS.Database;
using AgentAAS.Documents;
using MongoDB.Driver;

namespace AgentAAS.Repositories
{
    public class ComponentSettingsRepository
    {
        private readonly IMongoCollection<ComponentSettingsDocument>
            settings;

        public ComponentSettingsRepository(
            MongoDbContext context)
        {
            settings = context
                .GetCollection<ComponentSettingsDocument>(
                    "component_settings"
                );
        }

        public List<ComponentSettingsDocument> GetAll()
        {
            return settings.Find(_ => true).ToList();
        }

        public void Save(ComponentSettingsDocument document)
        {
            settings.ReplaceOne(
                s => s.ComponentId == document.ComponentId,
                document,
                new ReplaceOptions
                {
                    IsUpsert = true
                }
            );
        }
    }
}