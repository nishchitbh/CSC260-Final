using AgentAAS.Users;
using AgentAAS.Entities;

using AgentAAS.Database;
using AgentAAS.Repositories;


MongoDbContext context = new MongoDbContext(
    Environment.GetEnvironmentVariable("MONGO_URI")
        ?? "mongodb://localhost:27017",
    "AgentAAS"
);

Business hospital = new Business(1, "Example Hospital");

UserRepository userRepo = new UserRepository(
    context,
    id => id == hospital.Id ? hospital : null
);

if (userRepo.GetByUsername("admin") == null)
{
    userRepo.Add(
        new PlatformAdmin(1, "admin", "admin123")
    );
}

if (userRepo.GetByUsername("hospital_admin") == null)
{
    userRepo.Add(
        new BusinessAdmin(
            2,
            "hospital_admin",
            "hospital123",
            hospital
        )
    );
}

Console.WriteLine("AgentAAS Login");

Console.Write("Username: ");
string username = Console.ReadLine() ?? "";

Console.Write("Password: ");
string password = Console.ReadLine() ?? "";

User? user = userRepo.GetByUsername(username);

if (user == null || !user.Authenticate(password))
{
    Console.WriteLine("Invalid credentials!");
    return;
}

Console.WriteLine($"Welcome, {user.Username}!");

switch (user)
{
    case PlatformAdmin:
        Console.WriteLine("Platform Admin Dashboard");
        break;

    case BusinessAdmin admin:
        Console.WriteLine("Business Admin Dashboard");
        Console.WriteLine($"Business: {admin.Business.Name}");
        break;
}