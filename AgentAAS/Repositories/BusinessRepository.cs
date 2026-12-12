using System;
using System.Collections.Generic;
using System.Text;
using AgentAAS.Database;
using AgentAAS.Documents;
using AgentAAS.Entities;
using MongoDB.Driver;

namespace AgentAAS.Repositories
{
    public class BusinessRepository
    {
        private readonly IMongoCollection<BusinessDocument> businesses;

        public BusinessRepository(MongoDbContext context)
        {
            businesses = context
                .GetCollection<BusinessDocument>("businesses");
        }

        public void Add(Business business)
        {
            businesses.InsertOne(new BusinessDocument
            {
                Id = business.Id,
                Name = business.Name,
                Configuration = business.Configuration
            });
        }

        public Business? GetById(int id)
        {
            var document = businesses
                .Find(b => b.Id == id)
                .FirstOrDefault();

            if (document == null)
                return null;

            return new Business(document.Id, document.Name, document.Configuration);
        }

        public List<Business> GetAll()
        {
            return businesses
                .Find(_ => true)
                .ToList()
                .Select(b => new Business(b.Id, b.Name, b.Configuration))
                .ToList();
        }

        public int GetNextId()
        {
            var last = businesses
                .Find(_ => true)
                .SortByDescending(b => b.Id)
                .FirstOrDefault();

            return (last?.Id ?? 0) + 1;
        }

        public bool Delete(int id)
        {
            return businesses
                .DeleteOne(b => b.Id == id)
                .DeletedCount > 0;
        }
        public bool UpdateConfiguration(Business business)
        {
            var update = Builders<BusinessDocument>
                .Update
                .Set(
                    b => b.Configuration,
                    business.Configuration
                );

            var result = businesses.UpdateOne(
                b => b.Id == business.Id,
                update
            );

            return result.MatchedCount > 0;
        }
    }
}
