using AgentAAS.Database;
using AgentAAS.Repositories;
using AgentAAS.Services;
using AgentAAS.UI;

MongoDbContext context = new MongoDbContext(
    "mongodb://127.0.0.1:27017",
    "AgentAAS"
);

BusinessRepository businessRepo = new BusinessRepository(context);

UserRepository userRepo = new UserRepository(
    context,
    businessRepo.GetById
);

AuthenticationService auth = new AuthenticationService(
    userRepo,
    businessRepo
);

ConsoleUI ui = new ConsoleUI(auth, businessRepo);

ui.Run();