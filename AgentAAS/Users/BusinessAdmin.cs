using System;
using System.Collections.Generic;
using System.Text;
using AgentAAS.Entities;
namespace AgentAAS.Users
{
    public class BusinessAdmin : User
    {
        public Business Business { get; }

        public BusinessAdmin(
            int id,
            string username,
            string password,
            Business business
        ) : base(id, username, password)
        {
            Business = business;
        }

        internal BusinessAdmin(
            int id,
            string username,
            byte[] passwordHash,
            byte[] salt,
            Business business
        ) : base(id, username, passwordHash, salt)
        {
            Business = business;
        }
    }
}
