using System;
using System.Collections.Generic;
using System.Text;
using MongoDB.Driver;


namespace AgentAAS.Database
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase database;
        public MongoDbContext(
            string connectionString,
            string databaseName
        )
        {
            MongoClient client = new MongoClient(connectionString);

            database = client.GetDatabase(databaseName);
        }

        public IMongoCollection<T> GetCollection<T>(string name)
        {
            return database.GetCollection<T>(name);
        }
    }
}
