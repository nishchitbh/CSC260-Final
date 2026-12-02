using System;
using System.Collections.Generic;
using System.Text;

using MongoDB.Driver;
using AgentAAS.Database;
using AgentAAS.Documents;
using AgentAAS.Users;
using AgentAAS.Entities;

namespace AgentAAS.Repositories
{
    public class UserRepository
    {
        private readonly IMongoCollection<UserDocument> users;

        private readonly Func<int, Business?> findBusiness;

        public UserRepository(
            MongoDbContext context,
            Func<int, Business?> findBusiness
        )
        {
            users = context.GetCollection<UserDocument>("users");

            this.findBusiness = findBusiness;

            CreateIndexes();
        }

        private void CreateIndexes()
        {
            var keys = Builders<UserDocument>.IndexKeys
                .Ascending(u => u.Username);

            var options = new CreateIndexOptions
            {
                Unique = true
            };

            users.Indexes.CreateOne(
                new CreateIndexModel<UserDocument>(keys, options)
            );
        }

        public void Add(User user)
        {
            users.InsertOne(ToDocument(user));
        }

        public User? GetByUsername(string username)
        {
            UserDocument? document = users
                .Find(u => u.Username == username)
                .FirstOrDefault();

            return document == null
                ? null
                : ToUser(document);
        }

        public User? GetById(int id)
        {
            UserDocument? document = users
                .Find(u => u.Id == id)
                .FirstOrDefault();

            return document == null
                ? null
                : ToUser(document);
        }

        public List<User> GetAll()
        {
            return users
                .Find(_ => true)
                .ToList()
                .Select(ToUser)
                .ToList();
        }

        public bool Delete(int id)
        {
            return users.DeleteOne(u => u.Id == id)
                .DeletedCount > 0;
        }

        public bool Update(User user)
        {
            var result = users.ReplaceOne(
                u => u.Id == user.Id,
                ToDocument(user)
            );

            return result.MatchedCount > 0;
        }

        private UserDocument ToDocument(User user)
        {
            return new UserDocument
            {
                Id = user.Id,
                Username = user.Username,
                PasswordHash = user.GetPasswordHash(),
                Salt = user.GetSalt(),

                Role = user switch
                {
                    PlatformAdmin => "PlatformAdmin",
                    BusinessAdmin => "BusinessAdmin",
                    _ => throw new InvalidOperationException(
                        "Unknown user type"
                    )
                },

                BusinessId = user is BusinessAdmin admin
                    ? admin.Business.Id
                    : null
            };
        }

        private User ToUser(UserDocument document)
        {
            return document.Role switch
            {
                "PlatformAdmin" => new PlatformAdmin(
                    document.Id,
                    document.Username,
                    document.PasswordHash,
                    document.Salt
                ),

                "BusinessAdmin" => new BusinessAdmin(
                    document.Id,
                    document.Username,
                    document.PasswordHash,
                    document.Salt,
                    findBusiness(document.BusinessId!.Value)
                        ?? throw new InvalidOperationException(
                            "Business not found"
                        )
                ),

                _ => throw new InvalidOperationException(
                    "Unknown user role"
                )
            };
        }
        public int GetNextId()
        {
            var last = users
                .Find(_ => true)
                .SortByDescending(u => u.Id)
                .FirstOrDefault();

            return (last?.Id ?? 0) + 1;
        }

        public bool UsernameExists(string username)
        {
            return users
                .Find(u => u.Username == username)
                .FirstOrDefault() != null;
        }

        public bool HasPlatformAdmin()
        {
            return users
                .Find(u => u.Role == "PlatformAdmin")
                .FirstOrDefault() != null;
        }

    }
}
