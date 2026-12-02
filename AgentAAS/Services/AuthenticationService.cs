using System;
using System.Collections.Generic;
using System.Text;

using AgentAAS.Users;
using AgentAAS.Entities;
using AgentAAS.Repositories;
using MongoDB.Driver;

namespace AgentAAS.Services
{
    public class AuthenticationService
    {
        private readonly UserRepository userRepo;
        private readonly BusinessRepository businessRepo;

        public AuthenticationService(
            UserRepository userRepo,
            BusinessRepository businessRepo)
        {
            this.userRepo = userRepo;
            this.businessRepo = businessRepo;
        }

        public bool HasPlatformAdmin()
        {
            return userRepo.HasPlatformAdmin();
        }

        public User? Login(string username, string password)
        {
            User? user = userRepo.GetByUsername(username.Trim());

            if (user == null)
                return null;

            if (!user.Authenticate(password))
                return null;

            return user;
        }

        public PlatformAdmin RegisterPlatformAdmin(
            string username,
            string password,
            PlatformAdmin? currentAdmin = null)
        {
            if (HasPlatformAdmin() && currentAdmin == null)
            {
                throw new InvalidOperationException(
                    "Only a platform admin can create another platform admin."
                );
            }

            username = username.Trim();

            ValidateCredentials(username, password);

            PlatformAdmin admin = new PlatformAdmin(
                userRepo.GetNextId(),
                username,
                password
            );

            userRepo.Add(admin);

            return admin;
        }

        public BusinessAdmin RegisterBusinessAdmin(
            string username,
            string password,
            string businessName)
        {
            username = username.Trim();
            businessName = businessName.Trim();

            ValidateCredentials(username, password);

            if (string.IsNullOrWhiteSpace(businessName))
            {
                throw new InvalidOperationException(
                    "Business name cannot be empty."
                );
            }

            Business business = new Business(
                businessRepo.GetNextId(),
                businessName
            );

            BusinessAdmin admin = new BusinessAdmin(
                userRepo.GetNextId(),
                username,
                password,
                business
            );

            businessRepo.Add(business);

            try
            {
                userRepo.Add(admin);
            }
            catch (MongoWriteException ex)
                when (ex.WriteError.Category ==
                      ServerErrorCategory.DuplicateKey)
            {
                businessRepo.Delete(business.Id);
                throw new InvalidOperationException(
                    "Account already exists."
                );
            }

            return admin;
        }

        private void ValidateCredentials(
            string username,
            string password)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new InvalidOperationException(
                    "Username cannot be empty."
                );
            }

            if (password.Length < 8)
            {
                throw new InvalidOperationException(
                    "Password must contain at least 8 characters."
                );
            }

            if (userRepo.UsernameExists(username))
            {
                throw new InvalidOperationException(
                    "Username already exists."
                );
            }
        }
    }
}
