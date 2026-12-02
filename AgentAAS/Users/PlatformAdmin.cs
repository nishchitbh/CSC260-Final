using System;
using System.Collections.Generic;
using System.Text;

namespace AgentAAS.Users
{
    public class PlatformAdmin : User
    {
        public PlatformAdmin(
            int id,
            string username,
            string password
        ) : base(id, username, password)
        {
        }
        internal PlatformAdmin(
            int id,
            string username,
            byte[] passwordHash,
            byte[] salt
        ) : base(id, username, passwordHash, salt)
        {
        }
    }
}
