using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;

namespace AgentAAS.Users
{
    public abstract class User
    {
        public int Id { get; }
        public string Username { get; }

        private readonly byte[] passwordHash;
        private readonly byte[] salt;

        // Creating a new user
        protected User(int id, string username, string password)
        {
            Id = id;
            Username = username;

            salt = RandomNumberGenerator.GetBytes(16);
            passwordHash = HashPassword(password);
        }

        // Loading an existing user from the database
        protected User(
            int id,
            string username,
            byte[] passwordHash,
            byte[] salt
        )
        {
            Id = id;
            Username = username;

            this.passwordHash = (byte[])passwordHash.Clone();
            this.salt = (byte[])salt.Clone();
        }

        internal byte[] GetPasswordHash()
        {
            return (byte[])passwordHash.Clone();
        }

        internal byte[] GetSalt()
        {
            return (byte[])salt.Clone();
        }

        private byte[] HashPassword(string password)
        {
            return Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                600000,
                HashAlgorithmName.SHA256,
                32
            );
        }

        public bool Authenticate(string password)
        {
            return CryptographicOperations.FixedTimeEquals(
                passwordHash,
                HashPassword(password)
            );
        }
    }
}
